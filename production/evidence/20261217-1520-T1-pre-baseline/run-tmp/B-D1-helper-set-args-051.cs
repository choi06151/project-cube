// CUBE T1 전 수집기용 인자 전달(수집기 파일에는 토큰을 두지 않으므로 별도 스크립트로 AppDomain 데이터에 쓴다). 치환: out=C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1520-T1-pre-baseline/raw/diag-matrix-B-D1.json;sha=e599d093cca53622644c4bb9a377cfeca3f1c3553fd8481b975d48b3a8464606;label=diag-B-D1 ("키=값;키=값")
System.AppDomain.CurrentDomain.SetData("t1pre.args", "out=C:/Users/choi0/Desktop/Projects/UnityPluginTest/production/evidence/20261217-1520-T1-pre-baseline/raw/diag-matrix-B-D1.json;sha=e599d093cca53622644c4bb9a377cfeca3f1c3553fd8481b975d48b3a8464606;label=diag-B-D1");
return new { set = true };
