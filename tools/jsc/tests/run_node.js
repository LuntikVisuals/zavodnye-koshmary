const fs=require('fs');const vm=require('vm');const ctx=vm.createContext({setTimeout:()=>{},console});
vm.runInContext(fs.readFileSync(process.argv[2],'utf8'),ctx);
Promise.resolve().then(()=>new Promise(r=>setTimeout(r,0))).then(()=>{console.log(vm.runInContext('finish()',ctx))});
