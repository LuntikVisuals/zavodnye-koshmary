module.exports=(env)=>{for(const map of ['pizza','park','anime','winslow','aqua']){env.start({map,role:'s',killer:'chorist'});console.log(map,env.ev('wwLoops().length'));env.ev('__T.finish()')}}
