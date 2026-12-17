// CUBE T1 전 수집기용 인자 전달(수집기 파일에는 토큰을 두지 않으므로 별도 스크립트로 AppDomain 데이터에 쓴다). 치환: out=C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1900-T1-r2/r1-1-h5/raw-B-s3/OFF2-screen.json;sha=54906d32a42b03097063eea85072dfb1baa963a9cbc15b5c432c26d9062f5eab;label=h5-B-OFF2 ("키=값;키=값")
System.AppDomain.CurrentDomain.SetData("t1pre.args", "out=C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1900-T1-r2/r1-1-h5/raw-B-s3/OFF2-screen.json;sha=54906d32a42b03097063eea85072dfb1baa963a9cbc15b5c432c26d9062f5eab;label=h5-B-OFF2");
return new { set = true };
