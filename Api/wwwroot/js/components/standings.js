function standingsComponent() {
   if (model.data.table.length === 0) return "";

   let rows = "";
   for (const row of model.data.table) {
      rows += /*html*/ `
         <tr>
            <th scope="row">${getTeamIcon(row.team)} ${escapeHtml(row.team)}</th>
            <td>${row.played}</td>
            <td>${row.wins}</td>
            <td>${row.draws}</td>
            <td>${row.losses}</td>
            <td>${row.goalsFor}–${row.goalsAgainst}</td>
            <td class="points">${row.points}</td>
         </tr>
      `;
   }
   return /*html*/ `
      <section class="section">
         <h2>Tabell</h2>
         <table class="standings">
            <thead>
               <tr>
                  <th scope="col">Lag</th>
                  <th scope="col"><abbr title="Kamper">K</abbr></th>
                  <th scope="col"><abbr title="Seire">S</abbr></th>
                  <th scope="col"><abbr title="Uavgjorte">U</abbr></th>
                  <th scope="col"><abbr title="Tap">T</abbr></th>
                  <th scope="col">Mål</th>
                  <th scope="col">Poeng</th>
               </tr>
            </thead>
            <tbody>${rows}</tbody>
         </table>
      </section>
   `;
}
