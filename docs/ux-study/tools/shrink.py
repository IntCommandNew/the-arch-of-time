# Writes the kit's 540 px screenshots (kit/screens_<lang>/<ID>.png) from screens_full/<ID>_<lang>.png.
import os, warnings
warnings.filterwarnings('ignore')
import pymupdf as fitz
here = os.path.dirname(os.path.abspath(__file__))
src = os.path.join(here, '..', 'screens_full')
for f in sorted(os.listdir(src)):
    if not f.endswith('.png'):
        continue
    lang, name = f[-6:-4], f[:-7]
    pix = fitz.Pixmap(os.path.join(src, f))
    if pix.alpha:
        pix = fitz.Pixmap(pix, 0)
    w = 540
    doc = fitz.open()
    page = doc.new_page(width=w, height=round(pix.height * w / pix.width))
    page.insert_image(page.rect, pixmap=pix)
    out = os.path.join(here, '..', 'kit', 'screens_' + lang)
    os.makedirs(out, exist_ok=True)
    page.get_pixmap(dpi=72).save(os.path.join(out, name + '.png'))
