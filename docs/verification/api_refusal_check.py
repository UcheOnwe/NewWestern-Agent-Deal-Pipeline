# Production-safe API check: every request must be refused, so it changes nothing.
# Usage: python docs/verification/api_refusal_check.py http://localhost:5012

import json,sys,urllib.request,urllib.error
base=sys.argv[1]
def call(path,user=None,method='GET',body=None):
    h={'X-Demo-User':str(user)} if user else {}
    if body is not None: h['Content-Type']='application/json'
    r=urllib.request.Request(base+path,headers=h,method=method,data=None if body is None else json.dumps(body).encode())
    try:
        with urllib.request.urlopen(r,timeout=60) as f:
            t=f.read().decode(); return f.status,(json.loads(t) if f.headers.get_content_type().endswith('json') else t)
    except urllib.error.HTTPError as e:
        t=e.read().decode()
        try: return e.code,json.loads(t)
        except Exception: return e.code,t
mine=call('/api/deals',1)[1]; theirs=call('/api/deals',2)[1]
lead=next(d for d in mine if d['stage']=='Lead'); other=theirs[0]
hist=lambda i:len(call(f'/api/deals/{i}',3)[1]['history'])
before=(hist(lead['id']),hist(other['id']))
mv=lambda **k:dict(fromStage='Lead',toStage='Evaluating',nextStep='x',nextStepDue='2099-01-01',**k)
cases=[
 ('no demo user',call('/api/deals'),400),
 ('unknown api route',call('/api/nope'),404),
 ('other agent read',call(f"/api/deals/{other['id']}",1),404),
 ('other agent write',call(f"/api/deals/{other['id']}/notes",1,'POST',{'text':'x'}),404),
 ('manager note',call(f"/api/deals/{lead['id']}/notes",3,'POST',{'text':'x'}),403),
 ('manager next step',call(f"/api/deals/{lead['id']}/next-step",3,'PUT',{'nextStep':'x','nextStepDue':'2099-01-01'}),403),
 ('manager move',call(f"/api/deals/{lead['id']}/moves",3,'POST',mv()),403),
 ('agent overview',call('/api/pipeline',1),403),
 ('skip to Closed',call(f"/api/deals/{lead['id']}/moves",1,'POST',dict(fromStage='Lead',toStage='Closed')),400),
 ('missing next step',call(f"/api/deals/{lead['id']}/moves",1,'POST',dict(fromStage='Lead',toStage='Evaluating')),400),
 ('past due date',call(f"/api/deals/{lead['id']}/next-step",1,'PUT',{'nextStep':'x','nextStepDue':'2020-01-01'}),400),
 ('fall through, no reason',call(f"/api/deals/{lead['id']}/moves",1,'POST',dict(fromStage='Lead',toStage='FellThrough')),400),
 ('offer on wrong move',call(f"/api/deals/{lead['id']}/moves",1,'POST',mv(offerAmount=5)),400),
 ('stale fromStage',call(f"/api/deals/{lead['id']}/moves",1,'POST',dict(fromStage='Evaluating',toStage='Lead',reason='x')),409),
 ('empty note',call(f"/api/deals/{lead['id']}/notes",1,'POST',{'text':'  '}),400),
 ('long note',call(f"/api/deals/{lead['id']}/notes",1,'POST',{'text':'x'*2001}),400),
]
bad=0
for name,(st,body),want in cases:
    ok=st==want; bad+=not ok
    print('ok ' if ok else 'BAD',st,name)
print('failures',bad,'| history unchanged:',before==(hist(lead['id']),hist(other['id'])))
sys.exit(1 if bad else 0)
