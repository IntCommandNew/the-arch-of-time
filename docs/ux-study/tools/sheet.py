import sys, warnings
warnings.filterwarnings('ignore')
import pymupdf as fitz
out, names = sys.argv[1], sys.argv[2:]
D='C:/Main/Unity/Projects/TheArchOfTime/docs/ux-study/screens_full/'
doc=fitz.open(); W,H=270,585
page=doc.new_page(width=W*len(names),height=H)
for i,n in enumerate(names):
    page.insert_image(fitz.Rect(i*W,0,(i+1)*W,H),filename=D+n+'.png')
page.get_pixmap(dpi=72).save(out)
