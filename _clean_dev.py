# -*- coding: utf-8 -*-

def load(path):
    data = open(path, 'rb').read()
    bom = data.startswith(b'\xef\xbb\xbf')
    text = data.decode('utf-8-sig' if bom else 'utf-8')
    nl = '\r\n' if '\r\n' in text else '\n'
    return text, nl, bom

def save(path, text, nl, bom):
    open(path, 'wb').write(text.encode('utf-8-sig' if bom else 'utf-8'))

def rep(text, old, new, nl, label=''):
    old = old.replace('\n', nl); new = new.replace('\n', nl)
    if old not in text:
        raise SystemExit('ANCHOR NOT FOUND [%s]:\n%s' % (label, old[:160]))
    return text.replace(old, new, 1)

p = 'Ui/SettingsForm.cs'
t, nl, bom = load(p)

# 1) 字段声明：删掉 _grpPlcDev/_grpPrnDev（Designer 已声明）
t = rep(t,
        '        private GroupBox _grpPlcDev, _grpPrnDev;   // 设备连接页 PLC / 打印机分组（迁移设计器前暂留）\n',
        '', nl, 'field-decl')

# 2) 构造函数：删掉 ArrangeDevCards 调用
t = rep(t,
        '            ArrangeDevCards();      // 设备连接页把 PLC / 打印机拆成两个独立分组\n',
        '', nl, 'ctor-call')

# 3) 删除 ArrangeDevCards / MakeDevGroup / MakeCenteredRows / MakeCenteredRow 四个方法
start_marker = '''        private void ArrangeDevCards()'''
end_marker = '''            wrap.Controls.Add(flow, 0, 1);
            return wrap;
        }

'''
idx_start = t.find(start_marker)
idx_end = t.find(end_marker, idx_start)
if idx_start < 0 or idx_end < 0:
    raise SystemExit('dev methods block not found')
t = t[:idx_start] + t[idx_end + len(end_marker):]

save(p, t, nl, bom)
print('SettingsForm.cs 设备页运行时代码已清理')
