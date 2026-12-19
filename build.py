"""Package the Windows and Linux reference builds."""
import hashlib
from pathlib import Path
import shutil
import subprocess
import tempfile
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parent
props = ET.parse(root / 'src/Directory.Build.props')
version = props.findtext('.//Version')
release = root / 'Releases' / version
release.mkdir(parents=True, exist_ok=True)
checks = []
for rid in props.findtext('.//RuntimeIdentifiers').split(';'):
    linux = rid == 'linux-x64'
    platform = 'Linux' if linux else 'Windows'
    name = f'DragonBall-Z-Legend-Recomp-v{version}-{platform}-x64'
    with tempfile.TemporaryDirectory(dir=root) as tmp:
        dest = Path(tmp) / name
        subprocess.run(['dotnet','publish','src/Game.csproj','-m:1','-c','Release',
                        '-r',rid,'--self-contained','-o',str(dest)],cwd=root,check=True)
        shutil.copytree(root/'assets',dest,dirs_exist_ok=True)
        shutil.copytree(root/'distribution',dest,dirs_exist_ok=True)
        shutil.copytree(root/'images', dest/'images')
        for f in ['PLAYER_GUIDE.txt', 'LICENSE-RecompOne', 'README.md', 'README.fr.md',
                  'recomplauncher.json',
                  'src/runtime-local/RecompOne.Runtime/Bios/Fonts/FONT_LICENSE.md',
                  'src/runtime-local/RecompOne.UI/Assets/Controllers/License.txt']:
            shutil.copy2(root/f,dest)
        if linux:
            shutil.copy2(root/'Jouer.sh',dest)
        (dest/'game').mkdir()
        for f in dest.rglob('*'):
            if f.is_symlink() or f.suffix.lower() in {'.cue','.bin','.iso','.chd','.sav','.log'} or f.name.lower()=='settings.json':
                raise ValueError(f)
        path = Path(shutil.make_archive(str(release/name),'gztar' if linux else 'zip',tmp,name))
        checks.append(hashlib.sha256(path.read_bytes()).hexdigest()+'  '+path.name)
(release/'SHA256SUMS.txt').write_text('\n'.join(checks)+'\n')
