// CUBE T1 전 수집기용 인자 전달(수집기 파일에는 토큰을 두지 않으므로 별도 스크립트로 AppDomain 데이터에 쓴다). 치환: out=production/evidence/20261217-2020-T2-r1/baseline-pre/raw/B-N1-screen-collector-t2-1.json;sha=03d9d63647c3091c7f936d5ad1c72769474dfb6b384e2d284c35b887b9eb7fbe;label=B-N1-screen-collector-t2-1 ("키=값;키=값")
System.AppDomain.CurrentDomain.SetData("t1pre.args", "out=production/evidence/20261217-2020-T2-r1/baseline-pre/raw/B-N1-screen-collector-t2-1.json;sha=03d9d63647c3091c7f936d5ad1c72769474dfb6b384e2d284c35b887b9eb7fbe;label=B-N1-screen-collector-t2-1");
return new { set = true };
