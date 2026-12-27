'use strict';
// The demo uses the browser's clock only. Weather is a user-selected simulation.
const scene = document.getElementById('scene');
const clock = document.getElementById('clock');
const ctx = clock.getContext('2d');
const buttons = document.querySelectorAll('[data-mode]');
const reduced = matchMedia('(prefers-reduced-motion: reduce)');
const tau = 2 * Math.PI;
let mode = 'moon';
function seeded(seed) {
  return () => ((seed = Math.imul(1664525, seed) + 1013904223 >>> 0) / 4294967296);
}

function landscape() {
  const w = scene.clientWidth, h = scene.clientHeight;
  const pixel = Math.min(devicePixelRatio || 1, 2);
  scene.width = Math.round(w * pixel);
  scene.height = Math.round(h * pixel);
  const c = scene.getContext('2d');
  c.scale(pixel, pixel);
  const rand = seeded(310);
  const sky = c.createLinearGradient(0, 0, 0, h);
  const hues = {
    moon: ['#061321','#163954','#62adba'],
    sun: ['#0a2336','#21566b','#fac483'],
    rain: ['#0b1b2e','#2b475d','#7ba3ac'],
    bolt: ['#0f132e','#35355d','#a19fca'],
    snow: ['#0b2336','#224963','#b6deea']
  }[mode];
  sky.addColorStop(0,hues[0]); sky.addColorStop(.69,hues[1]); sky.addColorStop(.94,hues[2]);
  c.fillStyle = sky; c.fillRect(0,0,w,h);
  const glow = c.createRadialGradient(.73*w,.44*h,0,.73*w,.44*h,.52*h);
  glow.addColorStop(0, mode === 'sun' ? '#ffd0823a' : '#23bfb921');
  glow.addColorStop(1,'#00000000');
  c.fillStyle = glow; c.fillRect(0,0,w,h);
  for(let i=0;i<w*h/2200;i++) {
    const x=rand()*w,y=rand()*h*.86;
    c.fillStyle = 'rgba(235,255,255,'+(rand()*.63+.08)+')';
    c.beginPath(); c.arc(x,y,.21+rand()**3*.96,0,tau); c.fill();
  }
  function ridge(points, color, trees) {
    const span = Math.min(255, h*.31, w*.34);
    const step = w/(points.length-1);
    let sway=0;
    c.fillStyle=color;
    c.beginPath(); c.moveTo(0,h+1);
    for(let x=0;x<=w;x++) {
      const i=Math.min(points.length-2, Math.floor(x/step));
      const level=points[i]+(points[i+1]-points[i])*(x/step-i);
      sway = .9*sway + (rand()-.5)*1.8;
      const y = h - span*level + Math.sin(x/9)*2 + Math.sin(x/29)*3 + sway;
      c.lineTo(x,y);
      if(trees && rand() < .22) {
        let size = span*(.016+rand()*.055)*trees;
        if(rand()<.12) size*=1.95;
        c.lineTo(x+1,y-size); c.lineTo(x+2.4,y);
      }
    }
    c.lineTo(w+1,h+1); c.fill();
  }
  ridge([.86,.67,.51,.64,.43,.59,.61,.76,.57,.4,.51,.4,.55,.74,.56,.71,.86], '#29566c',0);
  ridge([.79,.6,.53,.38,.31,.44,.51,.43,.46,.32,.39,.58,.6,.65,.52], '#193e55',0);
  ridge([.53,.49,.33,.22,.31,.34,.23,.16,.24,.34,.43,.5], '#102d42',.8);
  ridge([.42,.3,.18,.06,.10,.09,.15,.29,.36], '#081725',1.7);
}

const random = seeded(50);
const drops = Array.from({length:52},()=>[random(),random(),random(),random()]);
const moon = new Path2D('M6 -17 A18 18 0 1 0 17 8 A17 17 0 0 1 6 -17Z');
const star = new Path2D('M0 -5Q.8 -.7 4 0 Q.8 .7 0 5 Q-.8 .7 -4 0 Q-.8 -.7 0 -5Z');
const cloud = new Path2D('M-51 10 C-65 9 -64 -12 -46 -12 C-42 -28 -25 -30 -16 -23 C-3 -50 31 -42 33 -15 C60 -18 68 10 48 10 Z');
const bolt = new Path2D('M2 -4 L-11 17 -2 17 -7 34 13 9 4 9 11 -4 Z');
function circle(x,y,r,color) {
  ctx.beginPath(); ctx.arc(x,y,r,0,tau);ctx.fillStyle=color;ctx.fill();
}
function line(x,y,a,b,width,color) {
  ctx.beginPath();ctx.moveTo(x,y);ctx.lineTo(a,b);
  ctx.strokeStyle=color;ctx.lineWidth=width;ctx.lineCap='round';ctx.stroke();
}
function shape(path,x,y,size,color,opacity=1) {
  ctx.save();ctx.translate(x,y);ctx.scale(size,size);
  ctx.fillStyle=color;ctx.globalAlpha=opacity;ctx.fill(path);ctx.restore();
}
function weather(t) {
  const x=113+Math.sin(t*.54)*3, y=29+Math.sin(t*.83)*2;
  if(mode==='moon') {
    ctx.save();ctx.shadowColor='#79c6ff';ctx.shadowBlur=34;
    shape(moon,x,y,1,'#bfeaff');ctx.restore();
    drops.slice(0,19).forEach(([a,b,c,d])=>{
      shape(star,11+256*a,7+71*b,.35+c*.63,'#e9faff',.61+.37*Math.sin(t*1.4+d*tau));
    });
  }else if(mode==='sun') {
    for(let i=0;i<12;i++) {
      const theta=t*.23+tau*i/12, a=Math.cos(theta),b=Math.sin(theta);
      line(x+21*a,y+21*b,x+26*a,y+26*b,2.1,'#ffbf5b');
    }
    ctx.save();ctx.shadowColor='#ffab20';ctx.shadowBlur=36;
    circle(x,y,16.5,'#ffcf68');ctx.restore();
  }else{
    [[70,39,.85],[192,35,.78],[129,47,1.09]].forEach(([a,b,c],i)=>{
      const g=ctx.createLinearGradient(0,-40,0,10);
      g.addColorStop(0,'#d7e9ffbf');g.addColorStop(1,'#6ba6e018');
      shape(cloud,a+13*Math.sin(t*.27+2*i),b+2*Math.sin(t*.5+i),c,g);
    });
    const snowy=mode==='snow';
    drops.forEach(([a,b,c,d],i)=>{
      const size=.52+c*.6;
      const cy=(a*83+t*(snowy?17:89)*size)%83+7;
      const cx=21+b*248+(snowy?7*Math.sin(t+d*tau):-cy*.19);
      ctx.globalAlpha=Math.min(1,(cy-7)/21,(90-cy)/13)*.87;
      if(snowy){
        if(i%4) circle(cx,cy,size*1.6,'#e8faff');
        else for(let j=0;j<3;j++){
          const u=4*size*Math.cos(t*.55+j*Math.PI/3),v=4*size*Math.sin(t*.55+j*Math.PI/3);
          line(cx-u,cy-v,cx+u,cy+v,1.2,'#e5f5ff');
        }
      }else line(cx,cy,cx+size*2,cy-size*11,1.3,'#7edaff');
    });
    ctx.globalAlpha=1;
    if(mode==='bolt') shape(bolt,115,37,1.32,'#ffdb80',.76+Math.cos(t*2)*.2);
  }
}

const china = {timeZone:'Asia/Shanghai'};
let lunar;
try {
  lunar=new Intl.DateTimeFormat('zh-CN-u-ca-chinese',{...china,year:'numeric',month:'long',day:'numeric'});
  if(lunar.resolvedOptions().calendar!=='chinese') lunar=null;
} catch { /* A sample image is available on GitHub for older browsers. */ }
function lunarDate(now) {
  if(!lunar) return null;
  const parts = Object.fromEntries(lunar.formatToParts(now).map(p=>[p.type,p.value]));
  if(!parts.yearName || !parts.month) return null;
  const day=Number(parts.day);
  if(!Number.isInteger(day) || day<1 || day>30) return null;
  const label=day===10?'初十':day===20?'二十':day===30?'三十':
    ['初','十','廿'][Math.floor(day/10)]+'一二三四五六七八九'[day%10-1];
  return ['农历  '+parts.yearName+'年',parts.month.replace('十一月','冬月').replace('十二月','腊月')+label];
}
const zone=new Intl.DateTimeFormat('en-GB',{...china,hour:'2-digit',minute:'2-digit',second:'2-digit',hourCycle:'h23'});
const dateFmt=new Intl.DateTimeFormat('zh-CN',{...china,year:'numeric',month:'long',day:'numeric'});
const weekday=new Intl.DateTimeFormat('zh-CN',{...china,weekday:'long'});
const mint='#98ffe4';
let lastSecond, time, rows;
function draw(t){
  const now=new Date(), second=Math.floor(+now/1000);
  if(second!==lastSecond) {
    lastSecond=second;
    time=zone.format(now).replace(/[^0-9]/g,'');
    rows=[dateFmt.format(now),weekday.format(now),lunarDate(now)];
    clock.setAttribute('aria-label','UTC+8 '+zone.format(now)+' '+rows.slice(0,2).join(' '));
  }
  ctx.setTransform(3,0,0,3,0,0);
  ctx.clearRect(0,0,280,166);
  weather(t);
  ctx.save();ctx.shadowColor='#020d1fbf';ctx.shadowBlur=9;ctx.shadowOffsetY=3;
  function text(s,x,y,size,align='center',color='#fff',weight=400){
    ctx.font=weight+' '+size+'px "Segoe UI", "Microsoft YaHei", "PingFang SC", sans-serif';
    ctx.fillStyle=color;ctx.textAlign=align;ctx.fillText(s,x,y);
  }
  [40,83,146,189].forEach((x,i)=>text(time[i],x,78,79,'center','#fff',300));
  circle(114.5,37,3.7,mint);circle(114.5,63,3.7,mint);
  text('UTC+8',240,34,14.5,'center',mint,600);
  text(time.slice(4),240,78,37);
  ctx.lineWidth=1.6;ctx.strokeStyle=mint;ctx.lineJoin='round';
  ctx.stroke(new Path2D('M22 100H37V113H22Z M22 104H37 M25 98V102 M33 98V102 M25 108H27 M31 108H33'));
  text(rows[0],49,113,17,'left');text(rows[1],260,113,17,'right');
  if(rows[2]){
    ctx.stroke(new Path2D('M31 128 A7.6 7.6 0 1 0 37 138 A8 8 0 0 1 31 128 Z'));
    shape(star,36,130.5,.75,mint);
    text(rows[2][0],49,142,17,'left');text(rows[2][1],260,142,17,'right');
  }
  ctx.restore();
}
function refresh(){
  if(!document.hidden) draw(reduced.matches?1.9:performance.now()/1000);
}
buttons.forEach(button=>button.addEventListener('click',()=>{
  mode=button.dataset.mode;
  for(const other of buttons) other.setAttribute('aria-pressed',String(other===button));
  landscape();refresh();
}));
window.addEventListener('resize',landscape);
document.addEventListener('visibilitychange',refresh);
landscape();refresh();
function step(){
  refresh();
  window.setTimeout(step,reduced.matches||document.hidden?1000:60);
}
step();
