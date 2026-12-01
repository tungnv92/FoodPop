const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict'),path=require('node:path');
vm.runInThisContext(fs.readFileSync('public/studio/lib/spine-canvas.js','utf8'));const runtime=vm.runInThisContext('spine');
const root='public/studio/spine/chef-v4',catalog=JSON.parse(fs.readFileSync('public/studio/catalog.json'));
const old=JSON.parse(fs.readFileSync('public/studio/spine/chef-v3/Chef.json'));assert(!old.animations.Boil_Shrimp,'Reproduce the missing shrimp animation in the old export');
const atlas=new runtime.TextureAtlas(fs.readFileSync(root+'/Chef.atlas.txt','utf8'));
for(const page of atlas.pages){const image=fs.readFileSync(path.join(root,page.name));assert.equal(image.readUInt32BE(16),page.width);assert.equal(image.readUInt32BE(20),page.height);}
const data=new runtime.SkeletonJson(new runtime.AtlasAttachmentLoader(atlas)).readSkeletonData(JSON.parse(fs.readFileSync(root+'/Chef.json')));
const skeleton=new runtime.Skeleton(data),state=new runtime.AnimationState(new runtime.AnimationStateData(data));state.data.defaultMix=0;
const actions=[...new Set([...Object.values(catalog.gameplay.actions).map(a=>a.name),catalog.gameplay.idle,catalog.gameplay.idleLoop])];
for(const name of actions){assert(data.findAnimation(name),'Missing animation: '+name);state.setAnimation(0,name,false);for(let i=0;i<100;i++){state.update(.025);state.apply(skeleton);skeleton.update(.025);skeleton.updateWorldTransform(runtime.Physics.update);}}
assert(fs.readFileSync('public/studio/play-demo.js','utf8').includes("AssetManager('spine/chef-v4/')"));
console.log('PASS: old shrimp animation missing reproduced; all '+actions.length+' mapped chef animations parsed/applied with production Spine runtime, 100 frames each; atlas/texture dimensions match.');
