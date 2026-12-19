import subprocess as sp,base64
data="PADLAB/1\nBlue Gamepad\n"+"0"*32+"\n13/6/1\nb0;0;1\n"+";0;1\n"*27
def start():
 p=sp.Popen(['BlueGamepad.exe','--background','--simulate'],stdin=sp.PIPE,stdout=sp.PIPE)
 p.stdin.write(base64.b64encode(data.encode()))
 p.stdin.close()
 return p
p=start()
print('reply',p.stdout.readline())
p2=start()
print('duplicate',p2.stdout.readline(),p2.wait(timeout=10))
print('exit',p.wait(timeout=10))
assert p.returncode==0 and p2.returncode==16
