function matchGalleryComponent() {
   if (model.data.matches.length === 0) return "";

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
   const savedPicture = model.data.pictures[match.number];
   const picture = savedPicture
      ? /*html*/ `<img src="${savedPicture}" alt="" />`
      : /*html*/ `<span class="frame-empty">${getTeamLogo(match.home)}${getTeamLogo(match.away)}</span>`;
   const result = match.isPlayed ? `${match.homeGoals} – ${match.awayGoals}` : "Ikke spilt";
   return /*html*/ `
      <a class="frame" href="#match/${match.number}">
         ${picture}
         <span class="frame-caption">
            <span>${escapeHtml(match.home)} mot ${escapeHtml(match.away)}</span>
            <span class="${match.isPlayed ? "frame-result" : ""}">${result}</span>
         </span>
      </a>
   `;
}
