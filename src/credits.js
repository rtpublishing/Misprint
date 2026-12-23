// CREDITS.md is the single source for names in the game and the repository.
let creditsPage = 0;
const creditsPerPage = 5;

function showCredits(page = 0) {
  creditsPage = page;
  change('credits');
}

function drawCredits() {
  const pages = Math.ceil(gameCredits.length / creditsPerPage);
  const first = creditsPage * creditsPerPage;
  const rows = gameCredits.slice(first, first + creditsPerPage);

  g.drawImage(newsprint, 0, 0);
  poly([0,0,460,0,284,720,0,720], red);
  tf(177,355,-.13);
  sprite('hero1x4', -4,-15,444,.5,.5);
  sprite('weapon',83,83,94,.38,.75);
  end();
  comic('CREDITS',222,108,93,yellow,-.12,1.2);
  roundButton('close',1225,46,back);

  small('MISPRINT   /   MIDNIGHT EDITION',480,61,22,yellow,'left');
  small((creditsPage+1)+' / '+pages,1155,61,20,paper,'right');
  ln(480,86,1155,86,red,4);
  rows.forEach(([name,work],i) => {
    const y = 138+i*94;
    g.textAlign='left';
    g.textBaseline='middle';
    g.fillStyle=paper;
    g.font='700 35px SeaSans,sans-serif';
    g.fillText(name,480,y,680);
    g.fillStyle=yellow;
    g.font='700 23px SeaSans,sans-serif';
    g.fillText(work,480,y+34,680);
  });
  tabButton('return','TITLE',157,631,190,55,back);
  if (creditsPage>0) tabButton('prev','PREV',805,633,176,52,()=>showCredits(creditsPage-1));
  if (creditsPage+1<pages) tabButton('next','NEXT',1042,633,176,52,()=>showCredits(creditsPage+1));
}
