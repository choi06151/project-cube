// CUBE T1 전 수집기용 인자 전달(수집기 파일에는 토큰을 두지 않으므로 별도 스크립트로 AppDomain 데이터에 쓴다). 치환: __ARGS__ ("키=값;키=값")
System.AppDomain.CurrentDomain.SetData("t1pre.args", "__ARGS__");
return new { set = true };
