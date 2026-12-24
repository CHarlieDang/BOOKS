# Tàng Thư Các · Kho sách AI, Dữ liệu & Lập trình

Kho sách cá nhân phục vụ việc tự học: lập trình Python, phân tích dữ liệu, toán cho máy học, Machine Learning, Deep Learning / NLP / LLM, và các chủ đề liên quan. Sách được xếp theo chủ đề, đặt tên thống nhất và có sẵn một trang tìm kiếm cùng chế độ đọc lật trang ngay trên máy.

## Dùng kho sách thế nào

| Muốn làm gì | Cách làm |
|---|---|
| Tìm và đọc sách | Bấm đúp `catalog/Mo-ke-sach.bat` (Windows). Trang thư viện mở trong trình duyệt: gõ tên sách, tác giả hoặc chủ đề (gõ không dấu cũng được), bấm vào sách để đọc dạng lật trang. Trang tự nhớ mình đọc tới đâu. |
| Tra nghĩa Anh–Việt khi đọc (không cần mạng) | Bôi đen từ rồi bấm "Tra nghĩa", hoặc gõ vào ô "Tra từ" và nhấn Enter. Bấm "Lưu vào ghi chú" để ôn lại sau. Nghĩa do AI dịch, chưa người soát; nguồn: `catalog/app/dict/ATTRIBUTION.txt` (CC BY-SA 4.0). |
| Xem nhanh không cần chạy gì | Mở `catalog/index.html`. Bấm vào sách sẽ mở PDF theo cách thường. |
| Lọc, ghi chú trong Excel | Mở `catalog/Danh-muc-sach.xlsx`: có lọc sẵn, cột "Mở" để bấm mở sách, cột "Đã đọc" và "Ghi chú" để tự điền. |
| Thêm sách mới | Thả file vào đúng thư mục chủ đề, đặt tên theo quy tắc bên dưới. Lần tới mở `Mo-ke-sach.bat`, danh mục tự cập nhật (hoặc bấm `catalog/Cap-nhat-danh-muc.bat`). |

## Trang thư viện và trang đọc

- **Giao diện tu tiên:** trang chào, rồi "Tiến vào Tàng Thư Các". Chư Điện (bản đồ trên tranh, đổi được sang dạng lưới) là các thư mục chủ đề, Vạn Quyển Lâu là toàn bộ sách.
- **Động Phủ:** đọc tiếp cuốn đang dở, cảnh giới tu luyện tính theo số trang đã đọc, "Bế quan ôn luyện" để ôn lại ghi chú (ẩn được).
- **Tìm và lọc:** theo trạng thái (chưa khai mở, đang tham ngộ, đã lĩnh hội), sắp xếp theo chủ đề, tên, độ dày hoặc mới nhất, ẩn slide.
- **Khi đọc:** ghi chú và tô màu chữ, đánh dấu trang, phóng to, nền ấm, tải ảnh trang, in ghi chú ra PDF, xuất / nhập ghi chú (JSON), tra nghĩa.
- **Cài đặt:** hai chế độ màu, Trầm Mộc và Trúc Giản.

Ghi chú và tiến độ đọc lưu trong trình duyệt trên máy, không đưa lên GitHub.

## App TangThuCac.exe (Windows)

Một cửa sổ có hai nút ("Tiến vào Tàng Thư Các" và "Thu thập Kinh Thư") thay cho hai file .bat, không hiện cửa sổ đen, nhật ký xem ngay trong app.

- **Tạo app:** bấm đúp `catalog/app/exe/build-exe.bat` (dùng trình biên dịch có sẵn của Windows), được `catalog/TangThuCac.exe`. File .exe không nằm trên git, sửa code xong thì biên dịch lại.
- **Dùng:** mở `catalog/TangThuCac.exe` rồi bấm "Tiến vào Tàng Thư Các" để mở kệ sách, "Thu thập Kinh Thư" để cập nhật danh mục. Đóng cửa sổ thì app thu xuống khay hệ thống; đóng hết tab trình duyệt thì máy chủ tự tắt.
- **Chia sẻ:** chạy `powershell -ExecutionPolicy Bypass -File catalog/app/exe/package.ps1` để tạo `catalog/TangThuCac-chia-se.zip` (chỉ app và giao diện, không có sách, tranh hay dữ liệu đọc). Người nhận giải nén, mở `TangThuCac.exe` và chọn thư mục sách của họ. Máy người nhận cần cài Python.

`Mo-ke-sach.bat` bật một máy chủ nhỏ chỉ chạy trong máy (http://localhost:8765), vì trình duyệt không cho trang web tự đọc file PDF trên ổ đĩa. Đóng cửa sổ đen là tắt. Cập nhật danh mục cần Python cùng hai thư viện `openpyxl` và `pypdf` (file .bat tự cài ở lần đầu).

## Cấu trúc thư mục

```
BOOKS_SHELVES/
├── 01.AI-General … 15.Chinese_Chess   sách theo chủ đề (có thư mục con khi cần)
├── catalog/
│   ├── Mo-ke-sach.bat            mở thư viện (tự cập nhật danh mục trước)
│   ├── Cap-nhat-danh-muc.bat     chỉ cập nhật danh mục + Excel + danh sách trong README
│   ├── index.html                trang thư viện (tự sinh)
│   ├── Danh-muc-sach.xlsx        danh mục Excel (tự sinh, giữ cột Đã đọc / Ghi chú)
│   └── app/                      phần chạy bên trong, không cần mở
│       ├── web/                  giao diện
│       │   ├── template.html     giao diện gốc của trang thư viện
│       │   ├── reader.html       trang đọc lật trang
│       │   └── dict.js           tra từ
│       ├── dict/                 dữ liệu từ điển Anh–Việt (tự sinh)
│       ├── tests/                node catalog/app/tests/dict.test.mjs
│       ├── scripts/
│       │   ├── build_catalog.py  quét kệ sách, sinh index.html, Excel, danh sách README
│       │   ├── serve.ps1         máy chủ cục bộ localhost:8765
│       │   ├── build_dict.py     dựng dict/ từ thichhoc-dict
│       │   └── glossary.tsv      thuật ngữ học máy, sửa rồi chạy lại build_dict.py
│       ├── assets/               tranh (art/) và phông chữ (fonts/)
│       ├── lib/                  pdf.js (Apache-2.0), page-flip (MIT)
│       └── exe/                  mã nguồn TangThuCac.exe, build-exe.bat, package.ps1
├── OperationLog/move-log.csv      nhật ký đổi tên, chuyển sách (để hoàn tác)
└── _Trung-lap/                   bản trùng, bản nháp cũ (giữ trên máy, không đưa lên GitHub)
```

## Quy tắc đặt tên

- `Tên sách (2nd Ed) - Tác giả.pdf`. Ba tác giả trở lên ghi `Tác giả đầu et al.`
- Sách Springer không rõ tác giả: `Tên sách (Springer 2017).pdf`
- Slide bài giảng để trong thư mục `Lecture-Slides` hoặc ghi `(slides)` trong tên.
- Bỏ các phần rác như `z-lib.org`, `PDFDrive`, mã ISBN.
- Thư mục chủ đề bắt đầu bằng số (`15.Ten-Chu-De`) thì danh mục tự nhận.

## Lưu ý về GitHub

- GitHub không nhận file trên 100 MB, nên `14.Robotics/Robotics Vision and Control (1st Ed, Springer 2011).pdf` chỉ có trên máy (đã ghi trong `.gitignore`).
- Thư mục `_Trung-lap/` không đưa lên repo.

## Danh sách sách

<!-- BOOK-LIST:START -->
_Tự động cập nhật: 176 sách, 26 slide._

| Chủ đề | Thư mục | Số file |
|---|---|---:|
| AI tổng quan | [`01.AI-General`](01.AI-General/) | 7 |
| Machine Learning | [`02.Machine-Learning`](02.Machine-Learning/) | 26 |
| Deep Learning / NLP / LLM | [`03.Deep-Learning-NLP-LLM`](03.Deep-Learning-NLP-LLM/) | 36 |
| Học tăng cường | [`04.Reinforcement-Learning`](04.Reinforcement-Learning/) | 3 |
| ML trong tài chính | [`05.ML-in-Finance`](05.ML-in-Finance/) | 3 |
| Toán học | [`06.Mathematics`](06.Mathematics/) | 42 |
| Thuật toán & CTDL | [`07.Algorithms-Data-Structures`](07.Algorithms-Data-Structures/) | 8 |
| Lập trình | [`08.Programming`](08.Programming/) | 26 |
| Bảo mật | [`09.Security`](09.Security/) | 1 |
| Não bộ, trí tuệ, nhân quả | [`10.Brain-Mind-Causality`](10.Brain-Mind-Causality/) | 3 |
| Phân tích dữ liệu & SQL | [`11.Data-Analysis-SQL`](11.Data-Analysis-SQL/) | 15 |
| Kỹ nghệ phần mềm | [`12.Software-Engineering`](12.Software-Engineering/) | 7 |
| Thị giác máy tính & Âm thanh | [`13.Computer-Vision-Audio`](13.Computer-Vision-Audio/) | 14 |
| Robotics | [`14.Robotics`](14.Robotics/) | 4 |
| Cờ tướng | [`15.Chinese_Chess`](15.Chinese_Chess/) | 7 |

### 01 · AI tổng quan
- [Algorithms for Decision Making](01.AI-General/Algorithms%20for%20Decision%20Making%20-%20Kochenderfer%2C%20Wheeler%2C%20Wray.pdf) — Kochenderfer, Wheeler, Wray · 690 trang
- [Artificial Intelligence A Modern Approach](01.AI-General/Artificial%20Intelligence%20A%20Modern%20Approach%20-%20Russell%2C%20Norvig.pdf) — Russell, Norvig · 1151 trang
- [Handbook of Artificial Intelligence](01.AI-General/Handbook%20of%20Artificial%20Intelligence.pdf) — 762 trang
- [Introduction to Artificial Intelligence](01.AI-General/Introduction%20to%20Artificial%20Intelligence%20%28Springer%202017%29.pdf) — Springer 2017 · 365 trang
- [Introduction to Evolutionary Computing](01.AI-General/Introduction%20to%20Evolutionary%20Computing%20%28Springer%202015%29.pdf) — Springer 2015 · 294 trang
- [Search Methodologies](01.AI-General/Search%20Methodologies%20%28Springer%202014%29.pdf) — Springer 2014 · 715 trang
- [The Mathematics of Artificial Intelligence](01.AI-General/The%20Mathematics%20of%20Artificial%20Intelligence%20-%20Gabriel%20Peyre.pdf) — Gabriel Peyre · 10 trang

### 02 · Machine Learning
- [AIO Exercise Book 2025](02.Machine-Learning/AIO%20Exercise%20Book%202025%20-%20AI%20VIET%20NAM.pdf) — AI VIET NAM · 2028 trang
- [An Introduction to Machine Learning](02.Machine-Learning/An%20Introduction%20to%20Machine%20Learning%20%28Springer%202017%29.pdf) — Springer 2017 · 348 trang
- [An Introduction to Statistical Learning](02.Machine-Learning/An%20Introduction%20to%20Statistical%20Learning%20-%20James%2C%20Witten%2C%20Hastie%2C%20Tibshirani.pdf) — James, Witten, Hastie, Tibshirani · 434 trang
- [Applied Predictive Modeling](02.Machine-Learning/Applied%20Predictive%20Modeling%20%28Springer%202013%29.pdf) — Springer 2013 · 595 trang
- [Data Science from Scratch](02.Machine-Learning/Data%20Science%20from%20Scratch%20-%20Joel%20Grus.pdf) — Joel Grus · 330 trang
- [Designing Machine Learning Systems](02.Machine-Learning/Designing%20Machine%20Learning%20Systems%20-%20Chip%20Huyen.pdf) — Chip Huyen · 470 trang
- [Foundations of Machine Learning](02.Machine-Learning/Foundations%20of%20Machine%20Learning%20%282nd%20Ed%29%20-%20Mohri%20et%20al.pdf) — Mohri et al · bản 2nd · 505 trang
- [Hands-On Machine Learning](02.Machine-Learning/Hands-On%20Machine%20Learning%20%282nd%20Ed%29%20-%20Aurelien%20Geron.pdf) — Aurelien Geron · bản 2nd · 851 trang
- [Hands-On Machine Learning with Scikit-Learn and TensorFlow](02.Machine-Learning/Hands-On%20Machine%20Learning%20with%20Scikit-Learn%20and%20TensorFlow%20%281st%20Ed%29%20-%20Aurelien%20Geron.pdf) — Aurelien Geron · bản 1st · 815 trang
- [Học máy khả diễn giải](02.Machine-Learning/H%E1%BB%8Dc%20m%C3%A1y%20kh%E1%BA%A3%20di%E1%BB%85n%20gi%E1%BA%A3i%20-%20Giang%20Nguyen%20et%20al.pdf) — Giang Nguyen et al · 337 trang
- [Introduction to Machine Learning with Python](02.Machine-Learning/Introduction%20to%20Machine%20Learning%20with%20Python%20-%20Muller%2C%20Guido.pdf) — Muller, Guido · 392 trang
- [Machine Learning A Probabilistic Perspective](02.Machine-Learning/Machine%20Learning%20A%20Probabilistic%20Perspective%20-%20Kevin%20P.%20Murphy.pdf) — Kevin P. Murphy · 1098 trang
- [Machine Learning Algorithms From Scratch With Python](02.Machine-Learning/Machine%20Learning%20Algorithms%20From%20Scratch%20With%20Python%20-%20Matthew%20Tichenor.pdf) — Matthew Tichenor · 237 trang
- [Machine Learning cơ bản](02.Machine-Learning/Machine%20Learning%20c%C6%A1%20b%E1%BA%A3n%20-%20V%C5%A9%20H%E1%BB%AFu%20Ti%E1%BB%87p.pdf) — Vũ Hữu Tiệp · 400 trang
- [Machine Learning in Medicine](02.Machine-Learning/Machine%20Learning%20in%20Medicine%20-%20a%20Complete%20Overview%20%28Springer%202015%29.pdf) — a Complete Overview (Springer 2015) · 498 trang
- [Machine Learning with Python Cookbook](02.Machine-Learning/Machine%20Learning%20with%20Python%20Cookbook%20-%20Chris%20Albon.pdf) — Chris Albon · 366 trang
- [Machine Learning with Python for Everyone](02.Machine-Learning/Machine%20Learning%20with%20Python%20for%20Everyone%20-%20Mark%20E.%20Fenner.pdf) — Mark E. Fenner · 588 trang
- [Neural Networks for Pattern Recognition](02.Machine-Learning/Neural%20Networks%20for%20Pattern%20Recognition%20-%20Christopher%20M.%20Bishop.pdf) — Christopher M. Bishop · 498 trang
- [Pattern Recognition and Machine Learning](02.Machine-Learning/Pattern%20Recognition%20and%20Machine%20Learning%20-%20Christopher%20M.%20Bishop.pdf) — Christopher M. Bishop · 803 trang
- [Pattern Recognition and Machine Learning (Solutions)](02.Machine-Learning/Pattern%20Recognition%20and%20Machine%20Learning%20%28Solutions%29%20-%20Christopher%20M.%20Bishop.pdf) — Christopher M. Bishop · 254 trang
- [Probabilistic Machine Learning Advanced Topics](02.Machine-Learning/Probabilistic%20Machine%20Learning%20Advanced%20Topics%20-%20Kevin%20P.%20Murphy.pdf) — Kevin P. Murphy · 1355 trang
- [Probabilistic Machine Learning An Introduction](02.Machine-Learning/Probabilistic%20Machine%20Learning%20An%20Introduction%20-%20Kevin%20P.%20Murphy.pdf) — Kevin P. Murphy · 860 trang
- [Statistical Learning From a Regression Perspective](02.Machine-Learning/Statistical%20Learning%20From%20a%20Regression%20Perspective%20%28Springer%202016%29.pdf) — Springer 2016 · 366 trang
- [The Elements of Statistical Learning](02.Machine-Learning/The%20Elements%20of%20Statistical%20Learning%20%282nd%20Ed%29%20-%20Hastie%2C%20Tibshirani%2C%20Friedman.pdf) — Hastie, Tibshirani, Friedman · bản 2nd · 764 trang

**Lecture-Slides**

- [Linear Regression and Gradient Descent](02.Machine-Learning/Lecture-Slides/Linear%20Regression%20and%20Gradient%20Descent%20%28slides%29%20-%20Andrew%20Ng.pdf) — Andrew Ng · 49 trang
- [Neural Networks Backpropagation](02.Machine-Learning/Lecture-Slides/Neural%20Networks%20Backpropagation%20%28slides%29%20-%20Andrew%20Ng.pdf) — Andrew Ng · 33 trang

### 03 · Deep Learning / NLP / LLM
- [AI Engineering](03.Deep-Learning-NLP-LLM/AI%20Engineering%20-%20Chip%20Huyen.pdf) — Chip Huyen · 991 trang
- [Deep Learning](03.Deep-Learning-NLP-LLM/Deep%20Learning%20-%20Goodfellow%2C%20Bengio%2C%20Courville.pdf) — Goodfellow, Bengio, Courville · 800 trang
- [Deep Learning for NLP](03.Deep-Learning-NLP-LLM/Deep%20Learning%20for%20NLP%20-%20Mihai%20Surdeanu.pdf) — Mihai Surdeanu · 358 trang
- [Deep Learning with Python](03.Deep-Learning-NLP-LLM/Deep%20Learning%20with%20Python%20-%20Francois%20Chollet.pdf) — Francois Chollet · 386 trang
- [Hands-On Large Language Models](03.Deep-Learning-NLP-LLM/Hands-On%20Large%20Language%20Models%20-%20Jay%20Alammar%2C%20Maarten%20Grootendorst.pdf) — Jay Alammar, Maarten Grootendorst · 598 trang
- [Introduction to Deep Learning](03.Deep-Learning-NLP-LLM/Introduction%20to%20Deep%20Learning%20%28Springer%202018%29.pdf) — Springer 2018 · 196 trang
- [Natural Language Processing with Python](03.Deep-Learning-NLP-LLM/Natural%20Language%20Processing%20with%20Python%20-%20Bird%2C%20Klein%2C%20Loper.pdf) — Bird, Klein, Loper · 504 trang
- [Neural Networks and Deep Learning](03.Deep-Learning-NLP-LLM/Neural%20Networks%20and%20Deep%20Learning%20-%20Charu%20C.%20Aggarwal.pdf) — Charu C. Aggarwal · 512 trang
- [NLP in Action](03.Deep-Learning-NLP-LLM/NLP%20in%20Action%20-%20Hobson%20Lane%20et%20al.pdf) — Hobson Lane et al · 545 trang
- [NLP with Transformers](03.Deep-Learning-NLP-LLM/NLP%20with%20Transformers%20-%20Tunstall%20et%20al.pdf) — Tunstall et al · 479 trang
- [Prompt Engineering (Whitepaper v7)](03.Deep-Learning-NLP-LLM/Prompt%20Engineering%20%28Whitepaper%20v7%29%20-%20Lee%20Boonstra.pdf) — Lee Boonstra · 68 trang
- [Quá trình học của mạng nơ-ron (chuyên đề luận án TS 2013)](03.Deep-Learning-NLP-LLM/Qu%C3%A1%20tr%C3%ACnh%20h%E1%BB%8Dc%20c%E1%BB%A7a%20m%E1%BA%A1ng%20n%C6%A1-ron%20%28chuy%C3%AAn%20%C4%91%E1%BB%81%20lu%E1%BA%ADn%20%C3%A1n%20TS%202013%29.pdf) — 144 trang
- [Speech and Language Processing (2nd Ed draft)](03.Deep-Learning-NLP-LLM/Speech%20and%20Language%20Processing%20%282nd%20Ed%20draft%29%20-%20Jurafsky%2C%20Martin.pdf) — Jurafsky, Martin · 1044 trang

**Lecture-Slides**

- [How CNNs Work](03.Deep-Learning-NLP-LLM/Lecture-Slides/How%20CNNs%20Work%20%28slides%29.pdf) — 91 trang
- [MIT 6.S191 Intro to Deep Learning L1](03.Deep-Learning-NLP-LLM/Lecture-Slides/MIT%206.S191%20Intro%20to%20Deep%20Learning%20L1%20-%20Amini%2C%20Soleimany.pdf) — Amini, Soleimany · 106 trang

**Lecture-Slides/NLP slides (Jurafsky)**

- [10.rel](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/10.rel.pdf) — Dan Jurafsky · 50 trang
- [11.AdvancedMaxent](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/11.AdvancedMaxent.pdf) — Dan Jurafsky · 40 trang
- [12.Maxent_PosTagging](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/12.Maxent_PosTagging.pdf) — Dan Jurafsky · 18 trang
- [13.Parsing-Intro](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/13.Parsing-Intro.pdf) — Dan Jurafsky · 23 trang
- [14.Parsing-Probabilistic](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/14.Parsing-Probabilistic.pdf) — Dan Jurafsky · 59 trang
- [15.Parsing-Lexicalization](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/15.Parsing-Lexicalization.pdf) — Dan Jurafsky · 43 trang
- [16.Parsing-Dependency](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/16.Parsing-Dependency.pdf) — Dan Jurafsky · 27 trang
- [17.ir-1-public](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/17.ir-1-public.pdf) — Dan Jurafsky · 49 trang
- [18.ir-2-public](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/18.ir-2-public.pdf) — Dan Jurafsky · 67 trang
- [19.sem](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/19.sem.pdf) — Dan Jurafsky · 80 trang
- [20.qa](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/20.qa.pdf) — Dan Jurafsky · 51 trang
- [21.summarization](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/21.summarization.pdf) — Dan Jurafsky · 35 trang
- [6.naivebayes](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/6.naivebayes.pdf) — Dan Jurafsky · 75 trang
- [7.sentiment](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/7.sentiment.pdf) — Dan Jurafsky · 81 trang
- [8.Maximum_Entropy_Classifiers_v2](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/8.Maximum_Entropy_Classifiers_v2.pdf) — Dan Jurafsky · 50 trang
- [9.Information_Extraction_and_Named_Entity_Recognition_v2](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/9.Information_Extraction_and_Named_Entity_Recognition_v2.pdf) — Dan Jurafsky · 32 trang
- [intro](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/intro.pdf) — Dan Jurafsky · 14 trang
- [languagemodeling](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/languagemodeling.pdf) — Dan Jurafsky · 88 trang
- [med](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/med.pdf) — Dan Jurafsky · 52 trang
- [spelling](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/spelling.pdf) — Dan Jurafsky · 51 trang
- [textprocessingboth](03.Deep-Learning-NLP-LLM/Lecture-Slides/NLP%20slides%20%28Jurafsky%29/textprocessingboth.pdf) — Dan Jurafsky · 46 trang

### 04 · Học tăng cường
- [Algorithms for Reinforcement Learning](04.Reinforcement-Learning/Algorithms%20for%20Reinforcement%20Learning%20-%20Csaba%20Szepesvari.pdf) — Csaba Szepesvari · 98 trang
- [Reinforcement Learning An Introduction](04.Reinforcement-Learning/Reinforcement%20Learning%20An%20Introduction%20-%20Sutton%2C%20Barto.pdf) — Sutton, Barto · 548 trang
- [Reinforcement Learning and Stochastic Optimization](04.Reinforcement-Learning/Reinforcement%20Learning%20and%20Stochastic%20Optimization%20-%20Warren%20B.%20Powell.pdf) — Warren B. Powell · 728 trang

### 05 · ML trong tài chính
- [Advances in Financial Machine Learning](05.ML-in-Finance/Advances%20in%20Financial%20Machine%20Learning%20-%20Marcos%20Lopez%20de%20Prado.pdf) — Marcos Lopez de Prado · 393 trang
- [Machine Learning in Finance](05.ML-in-Finance/Machine%20Learning%20in%20Finance%20-%20Dixon%2C%20Halperin%2C%20Bilokon.pdf) — Dixon, Halperin, Bilokon · 565 trang
- [Statistics and Data Analysis for Financial Engineering](05.ML-in-Finance/Statistics%20and%20Data%20Analysis%20for%20Financial%20Engineering%20%28Springer%202015%29.pdf) — Springer 2015 · 736 trang

### 06 · Toán học

**Algebra-Analysis**

- [Algebra](06.Mathematics/Algebra-Analysis/Algebra%20%28Springer%202002%29.pdf) — Springer 2002 · 923 trang
- [Analysis for Computer Scientists](06.Mathematics/Algebra-Analysis/Analysis%20for%20Computer%20Scientists%20%28Springer%202018%29.pdf) — Springer 2018 · 372 trang
- [Understanding Analysis](06.Mathematics/Algebra-Analysis/Understanding%20Analysis%20%28Springer%202015%29.pdf) — Springer 2015 · 320 trang

**Calculus**

- [Calculus](06.Mathematics/Calculus/Calculus%20-%20Gilbert%20Strang.pdf) — Gilbert Strang · 671 trang
- [Calculus Volume 1](06.Mathematics/Calculus/Calculus%20Volume%201%20-%20OpenStax.pdf) — OpenStax · 875 trang
- [Calculus Volume 2](06.Mathematics/Calculus/Calculus%20Volume%202%20-%20OpenStax.pdf) — OpenStax · 829 trang
- [Calculus Volume 3](06.Mathematics/Calculus/Calculus%20Volume%203%20-%20OpenStax.pdf) — OpenStax · 1023 trang
- [Multivariate Calculus and Geometry](06.Mathematics/Calculus/Multivariate%20Calculus%20and%20Geometry%20%28Springer%202014%29.pdf) — Springer 2014 · 256 trang

**Differential-Equations-Modelling**

- [Applied Partial Differential Equations](06.Mathematics/Differential-Equations-Modelling/Applied%20Partial%20Differential%20Equations%20%28Springer%202015%29.pdf) — Springer 2015 · 294 trang
- [Introduction to Partial Differential Equations](06.Mathematics/Differential-Equations-Modelling/Introduction%20to%20Partial%20Differential%20Equations%20%28Springer%202014%29.pdf) — Springer 2014 · 655 trang
- [Introduction to Partial Differential Equations](06.Mathematics/Differential-Equations-Modelling/Introduction%20to%20Partial%20Differential%20Equations%20%28Springer%202016%29.pdf) — Springer 2016 · 293 trang
- [Methods of Mathematical Modelling](06.Mathematics/Differential-Equations-Modelling/Methods%20of%20Mathematical%20Modelling%20%28Springer%202015%29.pdf) — Springer 2015 · 309 trang

**Discrete-Math**

- [Guide to Discrete Mathematics](06.Mathematics/Discrete-Math/Guide%20to%20Discrete%20Mathematics%20%28Springer%202016%29.pdf) — Springer 2016 · 378 trang

**Linear-Algebra**

- [Applied Linear Algebra](06.Mathematics/Linear-Algebra/Applied%20Linear%20Algebra%20%28Springer%202018%29.pdf) — Springer 2018 · 702 trang
- [Basics of Linear Algebra for Machine Learning](06.Mathematics/Linear-Algebra/Basics%20of%20Linear%20Algebra%20for%20Machine%20Learning%20-%20Jason%20Brownlee.pdf) — Jason Brownlee · 212 trang
- [Giáo trình Đại số tuyến tính](06.Mathematics/Linear-Algebra/Gi%C3%A1o%20tr%C3%ACnh%20%C4%90%E1%BA%A1i%20s%E1%BB%91%20tuy%E1%BA%BFn%20t%C3%ADnh%20-%20B%C3%B9i%20Xu%C3%A2n%20Di%E1%BB%87u.pdf) — Bùi Xuân Diệu · 97 trang
- [Linear Algebra](06.Mathematics/Linear-Algebra/Linear%20Algebra%20%28Springer%202015%29.pdf) — Springer 2015 · 321 trang
- [Linear Algebra and Analytic Geometry for Physical Sciences](06.Mathematics/Linear-Algebra/Linear%20Algebra%20and%20Analytic%20Geometry%20for%20Physical%20Sciences%20%28Springer%202018%29.pdf) — Springer 2018 · 348 trang
- [Linear Algebra Done Right](06.Mathematics/Linear-Algebra/Linear%20Algebra%20Done%20Right%20%283rd%20Ed%29%20-%20Sheldon%20Axler.pdf) — Sheldon Axler · bản 3rd · 352 trang
- [Linear Algebra for Everyone](06.Mathematics/Linear-Algebra/Linear%20Algebra%20for%20Everyone%20-%20Gilbert%20Strang.pdf) — Gilbert Strang · 236 trang
- [The Matrix Cookbook](06.Mathematics/Linear-Algebra/The%20Matrix%20Cookbook%20-%20Petersen%2C%20Pedersen.pdf) — Petersen, Pedersen · 72 trang

**Math-for-ML**

- [Mathematics for Machine Learning](06.Mathematics/Math-for-ML/Mathematics%20for%20Machine%20Learning%20-%20Deisenroth%2C%20Faisal%2C%20Ong.pdf) — Deisenroth, Faisal, Ong · 417 trang

**Optimization**

- [Algorithms for Optimization](06.Mathematics/Optimization/Algorithms%20for%20Optimization%20-%20Kochenderfer%2C%20Wheeler.pdf) — Kochenderfer, Wheeler · 520 trang
- [Linear and Nonlinear Programming](06.Mathematics/Optimization/Linear%20and%20Nonlinear%20Programming%20%28Springer%202016%29.pdf) — Springer 2016 · 547 trang
- [Linear Programming](06.Mathematics/Optimization/Linear%20Programming%20%28Springer%202014%29.pdf) — Springer 2014 · 420 trang

**Probability-Statistics**

- [A Modern Introduction to Probability and Statistics](06.Mathematics/Probability-Statistics/A%20Modern%20Introduction%20to%20Probability%20and%20Statistics%20%28Springer%202005%29.pdf) — Springer 2005 · 485 trang
- [Applied Statistics and Probability for Engineers](06.Mathematics/Probability-Statistics/Applied%20Statistics%20and%20Probability%20for%20Engineers%20%287th%20Ed%29%20-%20Montgomery%2C%20Runger.pdf) — Montgomery, Runger · bản 7th · 710 trang
- [Bayesian Essentials with R](06.Mathematics/Probability-Statistics/Bayesian%20Essentials%20with%20R%20%28Springer%202014%29.pdf) — Springer 2014 · 305 trang
- [Clinical Data Analysis on a Pocket Calculator](06.Mathematics/Probability-Statistics/Clinical%20Data%20Analysis%20on%20a%20Pocket%20Calculator%20%28Springer%202016%29.pdf) — Springer 2016 · 328 trang
- [Introduction to Statistics and Data Analysis](06.Mathematics/Probability-Statistics/Introduction%20to%20Statistics%20and%20Data%20Analysis%20%28Springer%202016%29.pdf) — Springer 2016 · 457 trang
- [Introduction to Time Series and Forecasting](06.Mathematics/Probability-Statistics/Introduction%20to%20Time%20Series%20and%20Forecasting%20%28Springer%202016%29.pdf) — Springer 2016 · 428 trang
- [Introductory Time Series with R](06.Mathematics/Probability-Statistics/Introductory%20Time%20Series%20with%20R%20%28Springer%202009%29.pdf) — Springer 2009 · 262 trang
- [Practical Statistics for Data Scientists](06.Mathematics/Probability-Statistics/Practical%20Statistics%20for%20Data%20Scientists%20%281st%20Ed%29%20-%20Peter%20Bruce%2C%20Andrew%20Bruce.pdf) — Peter Bruce, Andrew Bruce · bản 1st · 562 trang
- [Practical Statistics for Data Scientists](06.Mathematics/Probability-Statistics/Practical%20Statistics%20for%20Data%20Scientists%20%282nd%20Ed%29%20-%20Bruce%2C%20Bruce%2C%20Gedeck.pdf) — Bruce, Bruce, Gedeck · bản 2nd · 363 trang
- [Probability for Statistics and Machine Learning](06.Mathematics/Probability-Statistics/Probability%20for%20Statistics%20and%20Machine%20Learning%20-%20Anirban%20DasGupta.pdf) — Anirban DasGupta · 796 trang
- [Regression Modeling Strategies](06.Mathematics/Probability-Statistics/Regression%20Modeling%20Strategies%20%28Springer%202015%29.pdf) — Springer 2015 · 598 trang
- [Simple Linear Regression](06.Mathematics/Probability-Statistics/Simple%20Linear%20Regression%20-%20Least%20Squares%20%28notes%29.pdf) — Least Squares (notes) · 3 trang
- [Statistical Analysis and Data Display](06.Mathematics/Probability-Statistics/Statistical%20Analysis%20and%20Data%20Display%20%28Springer%202015%29.pdf) — Springer 2015 · 909 trang
- [Statistical Analysis of Clinical Data on a Pocket Calculator](06.Mathematics/Probability-Statistics/Statistical%20Analysis%20of%20Clinical%20Data%20on%20a%20Pocket%20Calculator%20%28Springer%202011%29.pdf) — Springer 2011 · 62 trang
- [Statistics and Analysis of Scientific Data](06.Mathematics/Probability-Statistics/Statistics%20and%20Analysis%20of%20Scientific%20Data%20%28Springer%202017%29.pdf) — Springer 2017 · 323 trang
- [Stochastic Processes and Calculus](06.Mathematics/Probability-Statistics/Stochastic%20Processes%20and%20Calculus%20%28Springer%202016%29.pdf) — Springer 2016 · 398 trang
- [Understanding Statistics Using R](06.Mathematics/Probability-Statistics/Understanding%20Statistics%20Using%20R%20%28Springer%202013%29.pdf) — Springer 2013 · 297 trang

### 07 · Thuật toán & CTDL
- [Algorithms Unlocked](07.Algorithms-Data-Structures/Algorithms%20Unlocked%20-%20Thomas%20H.%20Cormen.pdf) — Thomas H. Cormen · 235 trang
- [Computational Geometry](07.Algorithms-Data-Structures/Computational%20Geometry%20%28Springer%202008%29.pdf) — Springer 2008 · 388 trang
- [Data Structures and Algorithms in Python](07.Algorithms-Data-Structures/Data%20Structures%20and%20Algorithms%20in%20Python%20-%20Goodrich%20et%20al.pdf) — Goodrich et al · 770 trang
- [Data Structures and Algorithms with Python](07.Algorithms-Data-Structures/Data%20Structures%20and%20Algorithms%20with%20Python%20%28Springer%202015%29.pdf) — Springer 2015 · 369 trang
- [Introduction to Algorithms](07.Algorithms-Data-Structures/Introduction%20to%20Algorithms%20-%20Cormen%20et%20al.pdf) — Cormen et al · 1312 trang
- [Learning Algorithms Through Programming and Puzzle Solving](07.Algorithms-Data-Structures/Learning%20Algorithms%20Through%20Programming%20and%20Puzzle%20Solving%20-%20Kulikov%2C%20Pevzner.pdf) — Kulikov, Pevzner · 157 trang
- [Problem Solving with Algorithms and Data Structures Using Python](07.Algorithms-Data-Structures/Problem%20Solving%20with%20Algorithms%20and%20Data%20Structures%20Using%20Python%20%282nd%20Ed%29%20-%20Miller%2C%20Ranum.pdf) — Miller, Ranum · bản 2nd · 240 trang
- [Think Complexity](07.Algorithms-Data-Structures/Think%20Complexity%20-%20Allen%20B.%20Downey.pdf) — Allen B. Downey · 148 trang

### 08 · Lập trình

**C-Cpp**

- [C How to Program](08.Programming/C-Cpp/C%20How%20to%20Program%20-%20Paul%20Deitel%2C%20Harvey%20Deitel.pdf) — Paul Deitel, Harvey Deitel · 1009 trang
- [C++ How to Program](08.Programming/C-Cpp/C%2B%2B%20How%20to%20Program%20-%20Paul%20Deitel%2C%20Harvey%20Deitel.pdf) — Paul Deitel, Harvey Deitel · 1065 trang

**Git-Regex-Tools**

- [LaTeX in 24 Hours](08.Programming/Git-Regex-Tools/LaTeX%20in%2024%20Hours%20%28Springer%202017%29.pdf) — Springer 2017 · 309 trang
- [Mastering Regular Expressions](08.Programming/Git-Regex-Tools/Mastering%20Regular%20Expressions%20%283rd%20Ed%29%20-%20Jeffrey%20Friedl.pdf) — Jeffrey Friedl · bản 3rd · 539 trang
- [Pro Git](08.Programming/Git-Regex-Tools/Pro%20Git%20-%20Scott%20Chacon%2C%20Ben%20Straub.pdf) — Scott Chacon, Ben Straub · 501 trang

**Python**

- [A Beginner's Guide to Python 3 Programming](08.Programming/Python/A%20Beginner%27s%20Guide%20to%20Python%203%20Programming%20-%20John%20Hunt.pdf) — John Hunt · 441 trang
- [Advanced Guide to Python 3 Programming](08.Programming/Python/Advanced%20Guide%20to%20Python%203%20Programming%20-%20John%20Hunt.pdf) — John Hunt · 494 trang
- [Django 3 By Example](08.Programming/Python/Django%203%20By%20Example%20%283rd%20Ed%29%20-%20Antonio%20Mele.pdf) — Antonio Mele · bản 3rd · 569 trang
- [Flask Web Development](08.Programming/Python/Flask%20Web%20Development%20-%20Miguel%20Grinberg.pdf) — Miguel Grinberg · 314 trang
- [Fluent Python](08.Programming/Python/Fluent%20Python%20-%20Luciano%20Ramalho.pdf) — Luciano Ramalho · 751 trang
- [Head First Python](08.Programming/Python/Head%20First%20Python%20%282nd%20Ed%29%20-%20Paul%20Barry.pdf) — Paul Barry · bản 2nd · 624 trang
- [Introduction to Computation and Programming Using Python](08.Programming/Python/Introduction%20to%20Computation%20and%20Programming%20Using%20Python%20-%20John%20V.%20Guttag.pdf) — John V. Guttag · 466 trang
- [Learning Python](08.Programming/Python/Learning%20Python%20%284th%20Ed%29%20-%20Mark%20Lutz.pdf) — Mark Lutz · bản 4th · 1213 trang
- [Learning Python](08.Programming/Python/Learning%20Python%20%285th%20Ed%29%20-%20Mark%20Lutz.pdf) — Mark Lutz · bản 5th · 1594 trang
- [Learning Python](08.Programming/Python/Learning%20Python%20%286th%20Ed%29%20-%20Mark%20Lutz.pdf) — Mark Lutz · bản 6th · 1269 trang
- [Mastering Python Regular Expressions](08.Programming/Python/Mastering%20Python%20Regular%20Expressions%20-%20Lopez%2C%20Romero.pdf) — Lopez, Romero · 110 trang
- [Python 3 400 Exercises and Solutions for Beginners](08.Programming/Python/Python%203%20400%20Exercises%20and%20Solutions%20for%20Beginners%20-%20Assad%20Patel.pdf) — Assad Patel · 560 trang
- [Python Cookbook](08.Programming/Python/Python%20Cookbook%20%283rd%20Ed%29%20-%20Beazley%2C%20Jones.pdf) — Beazley, Jones · bản 3rd · 706 trang
- [Python Crash Course](08.Programming/Python/Python%20Crash%20Course%20%282nd%20Ed%29%20-%20Eric%20Matthes.pdf) — Eric Matthes · bản 2nd · 548 trang
- [Python for ArcGIS](08.Programming/Python/Python%20for%20ArcGIS%20%28Springer%202015%29.pdf) — Springer 2015 · 544 trang
- [Python Notes for Professionals](08.Programming/Python/Python%20Notes%20for%20Professionals%20-%20GoalKicker.pdf) — GoalKicker · 814 trang
- [Python Tricks](08.Programming/Python/Python%20Tricks%20-%20Dan%20Bader.pdf) — Dan Bader · 299 trang
- [The Biggest Python Programming eBook of 2019 (tuyen tap)](08.Programming/Python/The%20Biggest%20Python%20Programming%20eBook%20of%202019%20%28tuyen%20tap%29.pdf) — 2344 trang
- [The Python Workbook](08.Programming/Python/The%20Python%20Workbook%20%28Springer%202014%29.pdf) — Springer 2014 · 169 trang
- [Think Python](08.Programming/Python/Think%20Python%20%282nd%20Ed%29%20-%20Allen%20B.%20Downey.pdf) — Allen B. Downey · bản 2nd · 244 trang
- [Think Python](08.Programming/Python/Think%20Python%20%283rd%20Ed%29%20-%20Allen%20B.%20Downey.pdf) — Allen B. Downey · bản 3rd · 328 trang

### 09 · Bảo mật
- [The Web Application Hacker's Handbook](09.Security/The%20Web%20Application%20Hacker%27s%20Handbook%20-%20Stuttard%2C%20Pinto.pdf) — Stuttard, Pinto · 914 trang

### 10 · Não bộ, trí tuệ, nhân quả
- [A Thousand Brains](10.Brain-Mind-Causality/A%20Thousand%20Brains%20-%20Jeff%20Hawkins.pdf) — Jeff Hawkins · 236 trang
- [On Intelligence](10.Brain-Mind-Causality/On%20Intelligence%20-%20Jeff%20Hawkins.pdf) — Jeff Hawkins · 174 trang
- [The Book of Why](10.Brain-Mind-Causality/The%20Book%20of%20Why%20-%20Judea%20Pearl%2C%20Dana%20Mackenzie.pdf) — Judea Pearl, Dana Mackenzie · 402 trang

### 11 · Phân tích dữ liệu & SQL
- [A Beginner's Guide to R](11.Data-Analysis-SQL/A%20Beginner%27s%20Guide%20to%20R%20%28Springer%202009%29.pdf) — Springer 2009 · 228 trang
- [Concise Guide to Databases](11.Data-Analysis-SQL/Concise%20Guide%20to%20Databases%20%28Springer%202013%29.pdf) — Springer 2013 · 316 trang
- [Data Analysis](11.Data-Analysis-SQL/Data%20Analysis%20%28Springer%202014%29.pdf) — Springer 2014 · 532 trang
- [Data Mining](11.Data-Analysis-SQL/Data%20Mining%20%28Springer%202015%29.pdf) — Springer 2015 · 746 trang
- [Data Science and Predictive Analytics](11.Data-Analysis-SQL/Data%20Science%20and%20Predictive%20Analytics%20%28Springer%202018%29.pdf) — Springer 2018 · 851 trang
- [Excel Data Analysis](11.Data-Analysis-SQL/Excel%20Data%20Analysis%20%28Springer%202019%29.pdf) — Springer 2019 · 358 trang
- [Introduction to Data Science](11.Data-Analysis-SQL/Introduction%20to%20Data%20Science%20%28Springer%202017%29.pdf) — Springer 2017 · 227 trang
- [Numerical Python](11.Data-Analysis-SQL/Numerical%20Python%20-%20Robert%20Johansson.pdf) — Robert Johansson · 709 trang
- [NumPy Cookbook](11.Data-Analysis-SQL/NumPy%20Cookbook%20%282nd%20Ed%29%20-%20Ivan%20Idris.pdf) — Ivan Idris · bản 2nd · 258 trang
- [Principles of Data Mining](11.Data-Analysis-SQL/Principles%20of%20Data%20Mining%20%28Springer%202016%29.pdf) — Springer 2016 · 530 trang
- [Python Data Analysis](11.Data-Analysis-SQL/Python%20Data%20Analysis%20-%20Bernd%20Klein.pdf) — Bernd Klein · 514 trang
- [Python for Data Analysis](11.Data-Analysis-SQL/Python%20for%20Data%20Analysis%20-%20Wes%20McKinney.pdf) — Wes McKinney · 541 trang
- [SQL for Data Analysis](11.Data-Analysis-SQL/SQL%20for%20Data%20Analysis%20-%20Cathy%20Tanimura.pdf) — Cathy Tanimura · 494 trang
- [The Data Science Design Manual](11.Data-Analysis-SQL/The%20Data%20Science%20Design%20Manual%20-%20Steven%20Skiena.pdf) — Steven Skiena · 456 trang
- [Introduction to Numerical Computing with NumPy](11.Data-Analysis-SQL/Introduction%20to%20Numerical%20Computing%20with%20NumPy%20%28slides%29%20-%20Enthought.pdf) — Enthought · 36 trang

### 12 · Kỹ nghệ phần mềm
- [Clean Code](12.Software-Engineering/Clean%20Code%20-%20Robert%20C.%20Martin.pdf) — Robert C. Martin · 462 trang
- [Foundations of Programming Languages](12.Software-Engineering/Foundations%20of%20Programming%20Languages%20%28Springer%202017%29.pdf) — Springer 2017 · 382 trang
- [Mastering Blockchain](12.Software-Engineering/Mastering%20Blockchain%20-%20Imran%20Bashir.pdf) — Imran Bashir · 697 trang
- [Modelling Computing Systems](12.Software-Engineering/Modelling%20Computing%20Systems%20%28Springer%202013%29.pdf) — Springer 2013 · 507 trang
- [Object-Oriented Analysis, Design and Implementation](12.Software-Engineering/Object-Oriented%20Analysis%2C%20Design%20and%20Implementation%20%28Springer%202015%29.pdf) — Springer 2015 · 479 trang
- [Refactoring](12.Software-Engineering/Refactoring%20-%20Martin%20Fowler.pdf) — Martin Fowler · 461 trang
- [The Pragmatic Programmer](12.Software-Engineering/The%20Pragmatic%20Programmer%20-%20Andrew%20Hunt%2C%20David%20Thomas.pdf) — Andrew Hunt, David Thomas · 352 trang

### 13 · Thị giác máy tính & Âm thanh
- [A Guide to Convolutional Neural Networks for Computer Vision](13.Computer-Vision-Audio/A%20Guide%20to%20Convolutional%20Neural%20Networks%20for%20Computer%20Vision%20-%20Khan%20et%20al.pdf) — Khan et al · 187 trang
- [Computer Vision](13.Computer-Vision-Audio/Computer%20Vision%20%28Springer%202011%29.pdf) — Springer 2011 · 824 trang
- [Convolutional Neural Networks in Visual Computing](13.Computer-Vision-Audio/Convolutional%20Neural%20Networks%20in%20Visual%20Computing%20-%20Venkatesan%2C%20Li.pdf) — Venkatesan, Li · 187 trang
- [Deep Learning for Computer Vision with Python](13.Computer-Vision-Audio/Deep%20Learning%20for%20Computer%20Vision%20with%20Python%20-%20Adrian%20Rosebrock.pdf) — Adrian Rosebrock · 332 trang
- [Digital Image Processing](13.Computer-Vision-Audio/Digital%20Image%20Processing%20%28Springer%202016%29.pdf) — Springer 2016 · 812 trang
- [Digital Signal Processing in Audio and Acoustical Engineering](13.Computer-Vision-Audio/Digital%20Signal%20Processing%20in%20Audio%20and%20Acoustical%20Engineering%20-%20Cox%2C%20Li.pdf) — Cox, Li · 243 trang
- [Fundamentals of Music Processing](13.Computer-Vision-Audio/Fundamentals%20of%20Music%20Processing%20-%20Meinard%20Muller.pdf) — Meinard Muller · 509 trang
- [Guide to Convolutional Neural Networks (Traffic-Sign Detection)](13.Computer-Vision-Audio/Guide%20to%20Convolutional%20Neural%20Networks%20%28Traffic-Sign%20Detection%29%20-%20Aghdam%2C%20Heravi.pdf) — Aghdam, Heravi · 303 trang
- [Hands-On Convolutional Neural Networks with TensorFlow](13.Computer-Vision-Audio/Hands-On%20Convolutional%20Neural%20Networks%20with%20TensorFlow%20-%20Zafar%20et%20al.pdf) — Zafar et al · 329 trang
- [Mastering OpenCV 4 with Python](13.Computer-Vision-Audio/Mastering%20OpenCV%204%20with%20Python%20-%20Alberto%20Fernandez%20Villan.pdf) — Alberto Fernandez Villan · 650 trang
- [Practical Convolutional Neural Networks](13.Computer-Vision-Audio/Practical%20Convolutional%20Neural%20Networks%20-%20Sewak%2C%20Karim%2C%20Pujari.pdf) — Sewak, Karim, Pujari · 354 trang
- [Practical Python and OpenCV](13.Computer-Vision-Audio/Practical%20Python%20and%20OpenCV%20-%20Adrian%20Rosebrock.pdf) — Adrian Rosebrock · 160 trang
- [Speech and Audio Processing for Coding, Enhancement and Recognition](13.Computer-Vision-Audio/Speech%20and%20Audio%20Processing%20for%20Coding%2C%20Enhancement%20and%20Recognition%20-%20Ogunfunmi%20et%20al.pdf) — Ogunfunmi et al · 347 trang
- [Speech and Audio Signal Processing](13.Computer-Vision-Audio/Speech%20and%20Audio%20Signal%20Processing%20%282nd%20Ed%29%20-%20Gold%2C%20Morgan%2C%20Ellis.pdf) — Gold, Morgan, Ellis · bản 2nd · 678 trang

### 14 · Robotics
- [Fundamentals of Robotic Mechanical Systems](14.Robotics/Fundamentals%20of%20Robotic%20Mechanical%20Systems%20%28Springer%202014%29.pdf) — Springer 2014 · 610 trang
- [Robotics](14.Robotics/Robotics%20%28Springer%202009%29.pdf) — Springer 2009 · 644 trang
- [Robotics Vision and Control](14.Robotics/Robotics%20Vision%20and%20Control%20%281st%20Ed%2C%20Springer%202011%29.pdf) — bản 1st · Springer 2011 · 572 trang
- [Robotics Vision and Control](14.Robotics/Robotics%20Vision%20and%20Control%20%282nd%20Ed%2C%20Springer%202017%29.pdf) — bản 2nd · Springer 2017 · 697 trang

### 15 · Cờ tướng
- [2017 - co tuong nhap mon](15.Chinese_Chess/2017%20-%20co%20tuong%20nhap%20mon%20-%20shopcotuong.com.pdf) — shopcotuong.com · 198 trang
- [Co The chon loc Tap1 (Tap chi Nguoi Choi Co) (Bigkool.net)](15.Chinese_Chess/Co%20The%20chon%20loc%20Tap1%20%28Tap%20chi%20Nguoi%20Choi%20Co%29%20%28Bigkool.net%29.pdf) — 108 trang
- [Co The chon loc Tap2 (106 Co The Bach Cuc Tuong Ky) (Bigkool.net.net)](15.Chinese_Chess/Co%20The%20chon%20loc%20Tap2%20%28106%20Co%20The%20Bach%20Cuc%20Tuong%20Ky%29%20%28Bigkool.net.net%29.pdf) — 110 trang
- [Mai Hoa Pho (Vuong Tai Viet](15.Chinese_Chess/Mai%20Hoa%20Pho%20%28Vuong%20Tai%20Viet%20-%2072%20trang%20%28ban%20dep%29%29%20%28bigkool.net%29.pdf) — 72 trang (ban dep)) (bigkool.net) · 72 trang
- [Mai Hoa Pho va Phan Mai Hoa (Vuong Tai Viet – Ba Kiet Nhan) (Bigkool.net)](15.Chinese_Chess/Mai%20Hoa%20Pho%20va%20Phan%20Mai%20Hoa%20%28Vuong%20Tai%20Viet%20%E2%80%93%20Ba%20Kiet%20Nhan%29%20%28Bigkool.net%29.pdf) — 88 trang
- [Phan Mai Hoa Pho Full (Ba Kiet Nhan](15.Chinese_Chess/Phan%20Mai%20Hoa%20Pho%20Full%20%28Ba%20Kiet%20Nhan%20-%20dich%20Vu%20Van%20Kien%29%20%28Bigkool.net%29.pdf) — dich Vu Van Kien) (Bigkool.net) · 7 trang
- [Quat Trung Bi Full (Chu Tan Trinh 1632) (Bigkool.net)](15.Chinese_Chess/Quat%20Trung%20Bi%20Full%20%28Chu%20Tan%20Trinh%201632%29%20%28Bigkool.net%29.pdf) — 190 trang
<!-- BOOK-LIST:END -->
