"""Quét kệ sách -> catalog/index.html + catalog/Danh-muc-sach.xlsx.
Chạy lại khi thêm sách: bấm đúp catalog/Cap-nhat-danh-muc.bat (hoặc: python catalog/app/scripts/build_catalog.py)."""
import json, re, subprocess, sys, urllib.parse
from pathlib import Path

APP = Path(__file__).resolve().parent.parent   # catalog/app: code and support files
OUT = APP.parent                                # catalog: what the user opens
ROOT = OUT.parent                               # the shelf
CACHE = APP / "pages-cache.json"  # page counts keyed by path|size|mtime, so re-runs take seconds
TOPIC_VI = {
    "01.AI-General": "AI tổng quan", "02.Machine-Learning": "Machine Learning",
    "03.Deep-Learning-NLP-LLM": "Deep Learning / NLP / LLM", "04.Reinforcement-Learning": "Học tăng cường",
    "05.ML-in-Finance": "ML trong tài chính", "06.Mathematics": "Toán học",
    "07.Algorithms-Data-Structures": "Thuật toán & CTDL", "08.Programming": "Lập trình",
    "09.Security": "Bảo mật", "10.Brain-Mind-Causality": "Não bộ, trí tuệ, nhân quả",
    "11.Data-Analysis-SQL": "Phân tích dữ liệu & SQL", "12.Software-Engineering": "Kỹ nghệ phần mềm",
    "13.Computer-Vision-Audio": "Thị giác máy tính & Âm thanh", "14.Robotics": "Robotics",
    "15.Chinese_Chess": "Cờ tướng",
}

def pages(p):
    try:
        import logging, pypdf  # Windows: installed by Cap-nhat-danh-muc.bat
        logging.disable(logging.WARNING)  # pypdf is chatty about damaged-but-readable files
        return len(pypdf.PdfReader(str(p), strict=False).pages)
    except Exception:
        pass  # not installed or a damaged PDF: try pdfinfo
    try:  # Linux fallback
        out = subprocess.run(["pdfinfo", str(p)], capture_output=True, text=True, timeout=30).stdout
        m = re.search(r"^Pages:\s+(\d+)", out, re.M)
        return int(m.group(1)) if m else None
    except Exception:
        return None

def parse(stem, folder):
    author = ""
    if " - " in stem:
        stem, author = stem.rsplit(" - ", 1)
    edition = publisher = year = ""
    kind = "Slide" if "Lecture-Slides" in folder or "(slides)" in stem else "Sách"
    m = re.search(r"\s*\(([^()]*)\)\s*$", stem)
    if m:
        bits = [b.strip() for b in m.group(1).split(",")]
        keep = []
        for b in bits:
            if re.fullmatch(r"\d+(st|nd|rd|th) Ed", b): edition = b.replace(" Ed", "")
            elif (s := re.fullmatch(r"Springer (\d{4})", b)): publisher, year = "Springer", s.group(1)
            elif b == "slides": pass
            else: keep.append(b)
        stem = stem[:m.start()] + (f" ({', '.join(keep)})" if keep else "")
    if "NLP slides (Jurafsky)" in folder and not author:
        author = "Dan Jurafsky"
    return stem.strip(), author, edition, publisher, year, kind

old = {}  # path -> pages, from the previous index.html
if (OUT / "index.html").exists():
    m = re.search(r"const BOOKS = (\[.*?\]);\n", (OUT / "index.html").read_text(encoding="utf-8"), re.S)
    if m: old = {b["path"]: b.get("pages") for b in json.loads(m.group(1).replace("<\\/", "</"))}
cache = json.loads(CACHE.read_text(encoding="utf-8")) if CACHE.exists() else {}
new_cache = {}
rows = []
for p in sorted(ROOT.rglob("*.pdf")):
    rel = p.relative_to(ROOT)
    if len(rel.parts) < 2 or not re.match(r"\d+\.", rel.parts[0]): continue  # only numbered topic folders
    top = rel.parts[0]
    st = p.stat(); key = f"{rel.as_posix()}|{st.st_size}|{int(st.st_mtime)}"
    n = cache.get(key) or pages(p) or old.get(rel.as_posix())
    new_cache[key] = n
    sub = "/".join(rel.parts[1:-1])
    title, author, ed, pub, year, kind = parse(p.stem, str(rel.parent))
    rows.append(dict(title=title, author=author, edition=ed, publisher=pub, year=year, kind=kind,
                     topic=top, topic_vi=TOPIC_VI.get(top, top.split(".", 1)[1].replace("-", " ").replace("_", " ")), sub=sub,
                     path=rel.as_posix(), mb=round(st.st_size / 2**20, 1), pages=n))
rows.sort(key=lambda r: (r["topic"], r["sub"], r["kind"] != "Sách", r["title"].lower()))
assert len(rows) > 0 and all(r["title"] for r in rows), "Không tìm thấy sách nào - kiểm tra lại thư mục"

# ---------- HTML (first, so the web is updated even if Excel is open) ----------
for r in rows:
    r["href"] = "../" + urllib.parse.quote(r["path"])
tpl = (APP / "web" / "template.html").read_text(encoding="utf-8")
data = json.dumps(rows, ensure_ascii=False).replace("</", "<\\/")
(OUT / "index.html").write_text(tpl.replace("/*DATA*/[]", data), encoding="utf-8")
CACHE.write_text(json.dumps(new_cache, ensure_ascii=False), encoding="utf-8")

# ---------- README: refresh the book list between the markers ----------
README, START, END = ROOT / "README.md", "<!-- BOOK-LIST:START -->", "<!-- BOOK-LIST:END -->"
if README.exists() and START in (txt := README.read_text(encoding="utf-8")) and END in txt:
    md = [f"_Tự động cập nhật: {sum(r['kind'] == 'Sách' for r in rows)} sách, "
          f"{sum(r['kind'] != 'Sách' for r in rows)} slide._", "",
          "| Chủ đề | Thư mục | Số file |", "|---|---|---:|"]
    topics = list(dict.fromkeys(r["topic"] for r in rows))
    for t in topics:
        md.append(f"| {next(r['topic_vi'] for r in rows if r['topic'] == t)} | [`{t}`]({urllib.parse.quote(t)}/) | {sum(r['topic'] == t for r in rows)} |")
    for t in topics:
        md += ["", f"### {t.split('.')[0]} · {next(r['topic_vi'] for r in rows if r['topic'] == t)}"]
        sub = None
        for r in (r for r in rows if r["topic"] == t):
            if r["sub"] != sub:
                sub = r["sub"]
                if sub: md += ["", f"**{sub}**", ""]
            meta = " · ".join(x for x in [r["author"], r["edition"] and "bản " + r["edition"],
                                          " ".join(x for x in [r["publisher"], r["year"]] if x),
                                          r["pages"] and f"{r['pages']} trang"] if x)
            md.append(f"- [{r['title']}]({urllib.parse.quote(r['path'])})" + (f" — {meta}" if meta else ""))
    i, j = txt.index(START) + len(START), txt.index(END)
    README.write_text(txt[:i] + "\n" + "\n".join(md) + "\n" + txt[j:], encoding="utf-8")
added = [r["path"] for r in rows if r["path"] not in old] if old else []
gone = sorted(set(old) - {r["path"] for r in rows})

# ---------- Excel ----------
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment
from openpyxl.worksheet.table import Table, TableStyleInfo
# keep the user's "Đã đọc"/"Ghi chú" from the previous file, matched by path
from openpyxl import load_workbook
notes = {}
if (OUT / "Danh-muc-sach.xlsx").exists():
    for v in load_workbook(OUT / "Danh-muc-sach.xlsx").active.iter_rows(min_row=2, values_only=True):
        if v and v[-1]: notes[v[-1]] = (v[12], v[13])
wb = Workbook(); ws = wb.active; ws.title = "Danh mục"
head = ["STT", "Tên sách", "Tác giả", "Bản", "NXB", "Năm", "Loại", "Chủ đề", "Thư mục con",
        "Số trang", "Dung lượng (MB)", "Mở file", "Đã đọc", "Ghi chú", "Đường dẫn"]
ws.append(head)
for i, r in enumerate(rows, 1):
    ws.append([i, r["title"], r["author"], r["edition"], r["publisher"], int(r["year"]) if r["year"] else None,
               r["kind"], f'{r["topic"]} · {r["topic_vi"]}', r["sub"], r["pages"], r["mb"], "Mở",
               *notes.get(r["path"], (None, None)), r["path"]])
    c = ws.cell(row=i + 1, column=12)
    c.hyperlink = "../" + r["path"]; c.font = Font(color="0563C1", underline="single")
widths = [5, 60, 32, 6, 9, 6, 7, 34, 26, 9, 10, 8, 9, 30, 70]
for i, w in enumerate(widths):
    ws.column_dimensions[chr(65 + i)].width = w
for c in ws[1]:
    c.font = Font(bold=True, color="FFFFFF"); c.fill = PatternFill("solid", fgColor="2F4858")
    c.alignment = Alignment(vertical="center")
tbl = Table(displayName="DanhMucSach", ref=f"A1:{chr(64 + len(head))}{len(rows) + 1}")
tbl.tableStyleInfo = TableStyleInfo(name="TableStyleLight9", showRowStripes=True)
ws.add_table(tbl); ws.freeze_panes = "C2"
xlsx_ok = True
try:
    wb.save(OUT / "Danh-muc-sach.xlsx")
except PermissionError:
    xlsx_ok = False

print(f"Trang web: {len(rows)} file ({sum(r['kind']=='Sách' for r in rows)} sách, "
      f"{sum(r['kind']=='Slide' for r in rows)} slide). Thiếu số trang: {sum(r['pages'] is None for r in rows)}")
for p in added: print("  + Mới:", p)
for p in gone: print("  - Không còn:", p)
if not added and not gone: print("  Không có thay đổi về danh sách sách.")
print("Excel: đã cập nhật (giữ nguyên cột Đã đọc / Ghi chú)." if xlsx_ok else
      "Excel: CHƯA cập nhật vì file Danh-muc-sach.xlsx đang mở. Đóng Excel rồi chạy lại.")
sys.exit(0 if xlsx_ok else 2)
