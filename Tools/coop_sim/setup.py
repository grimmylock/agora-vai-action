# Patches a throwaway copy of the project for the simulated co-op: its own save folder, a direct 127.0.0.1 link instead of the
# relay session, and the test phase. Usage: python setup.py <copy dir> <save dir> <AutoCheckCoop.cs>
import sys, shutil
root, saves, test = sys.argv[1:]
def patch(path, old, new):
    p = f'{root}/{path}'; s = open(p, 'rb').read()
    if b'\r\n' in s: old, new = old.replace('\n', '\r\n'), new.replace('\n', '\r\n')
    assert s.count(old.encode()) == 1, (path, old, s.count(old.encode()))
    open(p, 'wb').write(s.replace(old.encode(), new.encode()))
patch('Assets/Scripts/GameCore/SaveSystem.cs', 'static string Dir => Root ?? (string.IsNullOrEmpty(Application.persistentDataPath) ? null : Path.Combine(Application.persistentDataPath, "saves"));', f'static string Dir => Root ?? @"{saves}";')
L = 'Assets/Scripts/Net/NgoLink.cs'
patch(L, '''                Manager();
                await SignIn();
                _session = await MultiplayerService.Instance.CreateSessionAsync(''', '''                Manager();
                if (Port() is ushort port) { ((UnityTransport)_nm.NetworkConfig.NetworkTransport).SetConnectionData("127.0.0.1", port, "127.0.0.1"); if (!_nm.StartHost()) throw new Exception("StartHost failed"); onCode("LOCAL"); return; }
                await SignIn();
                _session = await MultiplayerService.Instance.CreateSessionAsync(''')
patch(L, '''                Manager();
                await SignIn();
                _session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);''', '''                Manager();
                if (Port() is ushort port) { ((UnityTransport)_nm.NetworkConfig.NetworkTransport).SetConnectionData("127.0.0.1", port); if (!_nm.StartClient()) throw new Exception("StartClient failed"); for (int i = 0; i < 300 && !_nm.IsConnectedClient; i++) await Task.Delay(100); if (!_nm.IsConnectedClient) throw new Exception("no connection"); onJoined(); return; }
                await SignIn();
                _session = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);''')
patch(L, '        public void Stop()', '        static ushort? Port() => ushort.TryParse(Environment.GetEnvironmentVariable("COOP_PORT"), out var v) ? v : (ushort?)null;\n\n        public void Stop()')
patch('Assets/Scripts/Editor/AutoCheck.cs', '        if (On("pause")) yield return PauseTest();', '        if (!string.IsNullOrEmpty(ph) && On("coop")) yield return CoopTest();\n        if (On("pause")) yield return PauseTest();')
shutil.copy(test, f'{root}/Assets/Scripts/Editor/AutoCheckCoop.cs')
print('patched', root)
