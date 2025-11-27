import os
import argparse
import subprocess
import re
import shutil
import static_ffmpeg
from ffmpeg_normalize import FFmpegNormalize

# Inject ffmpeg into PATH
static_ffmpeg.add_paths()

SUPPORTED_FORMATS = {
    '.mp3': 'libmp3lame',
    '.ogg': 'libvorbis',
    '.wav': 'pcm_s16le'
}

def get_current_peak(file_path):
    """Runs a fast analysis pass to get max_volume."""
    cmd = [
        'ffmpeg',
        '-i', file_path,
        '-af', 'volumedetect',
        '-f', 'null',
        '/dev/null'
    ]

    # Run ffmpeg and capture stderr (where volumedetect prints)
    result = subprocess.run(cmd, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE, text=True)

    # Regex to find "max_volume: -5.0 dB"
    match = re.search(r"max_volume: ([\-\d\.]+) dB", result.stderr)
    if match:
        return float(match.group(1))
    return None

def run_normalization(root_dir, target_db, tolerance=0.5):
    print(f"Scanning {root_dir} for files not within {target_db} ±{tolerance}dB...")

    # Pre-initialize normalizers
    normalizers = {}
    for ext, codec in SUPPORTED_FORMATS.items():
        normalizers[ext] = FFmpegNormalize(
            normalization_type="peak",
            target_level=target_db,
            audio_codec=codec,
            progress=False
        )

    processed_count = 0
    skipped_count = 0

    for root, _, files in os.walk(root_dir):
        for file in files:
            _, ext = os.path.splitext(file)
            ext = ext.lower()

            if ext not in SUPPORTED_FORMATS:
                continue

            full_path = os.path.join(root, file)

            # 1. Optimization: Check existing level
            current_peak = get_current_peak(full_path)

            if current_peak is not None:
                diff = abs(current_peak - target_db)
                if diff <= tolerance:
                    print(f"[SKIP] {file} (Peak: {current_peak}dB is close enough)")
                    skipped_count += 1
                    continue

            # 2. Process if needed
            print(f"[PROCESS] {file} (Peak: {current_peak}dB -> Target: {target_db}dB)")

            temp_output = f"{full_path}_temp{ext}"

            try:
                norm = normalizers[ext]
                norm.media_files = []
                norm.add_media_file(full_path, temp_output)
                norm.run_normalization()

                # Atomic Swap to preserve Unity Meta files
                os.replace(temp_output, full_path)
                processed_count += 1

            except Exception as e:
                print(f"[ERROR] {file}: {e}")
                if os.path.exists(temp_output):
                    os.remove(temp_output)

    print(f"\nSummary: {processed_count} normalized, {skipped_count} skipped.")

if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Smart Unity Audio Normalizer")
    parser.add_argument("--root", required=True, help="Assets directory")
    parser.add_argument("--target", type=float, default=-5.0, help="Target Peak dB")
    args = parser.parse_args()

    # Ensure Unity is closed to prevent meta file conflict
    run_normalization(args.root, args.target)