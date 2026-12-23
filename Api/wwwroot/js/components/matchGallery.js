function matchGalleryComponent() {
   let html = "";
   for (const match of model.data.matches) {
      html += getMatchFrame(match);
   }
   return /*html*/ `
      <section class="section">
         <h2>Kamper</h2>
         <div class="gallery">${html}</div>
      </section>
   `;
}

function getMatchFrame(match) {
   const picture = match.isPlayed
      ? /*html*/ `<img src="${model.data.pictures[match.number]}" alt="" />`
      : /*html*/ `<span class="frame-empty">${getTeamLogo(match.home)}${getTeamLogo(match.away)}</span>`;
   const result = match.isPlayed ? `${match.homeGoals} – ${match.awayGoals}` : "Ikke spilt";
   return /*html*/ `
      <a class="frame" href="#match/${match.number}">
         ${picture}
         <span class="frame-caption">
            <span>${match.home} mot ${match.away}</span>
            <span class="${match.isPlayed ? "frame-result" : ""}">${result}</span>
         </span>
      </a>
   `;
}
