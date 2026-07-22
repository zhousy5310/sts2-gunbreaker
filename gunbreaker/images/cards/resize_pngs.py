from pathlib import Path

from PIL import Image


TARGET_SIZE = (250, 190)


def main() -> None:
    folder = Path(__file__).resolve().parent
    png_files = sorted(folder.rglob("*.png"))

    if not png_files:
        print("No PNG files found.")
        return

    for path in png_files:
        with Image.open(path) as image:
            if image.size == TARGET_SIZE:
                print(f"Skipped {path.relative_to(folder)} (already 250x190)")
                continue

            resized = image.resize(TARGET_SIZE, Image.Resampling.LANCZOS)
            resized.save(path, format="PNG")
            print(f"Resized {path.relative_to(folder)} to 250x190")


if __name__ == "__main__":
    main()
