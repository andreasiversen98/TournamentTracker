function homeView() {
   return /*html*/ `
      <div class="home-intro">
         <header class="home-header">
            <div>
               <h1>Turnering</h1>
               <p class="home-description">Alle lagene møtes én gang, og hver kamp tegner sitt eget bilde.</p>
            </div>
            <div class="home-status">
               <p>${countPlayedMatches()} av ${model.data.matches.length} kamper er spilt</p>
               ${getNextMatchLink()}
            </div>
         </header>
         ${teamLineupComponent()}
      </div>
      <main>
         ${matchGalleryComponent()}
         ${standingsComponent()}
      </main>
   `;
}

function getNextMatchLink() {
   const match = getNextMatch();
   if (!match) return "";
   return /*html*/ `<a class="button" href="#match/${match.number}">Neste kamp: ${match.home} mot ${match.away}</a>`;
}
