with open(r'BTL_SQL_LTWEB/Controllers/HomeController.cs', 'r', encoding='utf-8') as f:
    lines = f.readlines()

for i, l in enumerate(lines, 1):
    if 'Convert.' in l:
        print(f"{i}: {l.strip()}")
