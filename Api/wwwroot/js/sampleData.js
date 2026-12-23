function createSampleTournament() {
   model.data.teams = [{ name: "Falk" }, { name: "Elg" }, { name: "Ulv" }, { name: "Rev" }];
   const pairs = [["Falk", "Elg"], ["Ulv", "Rev"], ["Falk", "Ulv"], ["Elg", "Rev"], ["Rev", "Falk"], ["Elg", "Ulv"]];
   model.data.matches = pairs.map(([home, away], index) => ({
      number: index + 1,
      home,
      away,
      isPlayed: false,
      homeGoals: null,
      awayGoals: null,
   }));
   playSampleMatch(1);
   playSampleMatch(2);
}

function playSampleMatch(number) {
   const match = model.data.matches.find((match) => match.number === number);
   const simulation = new MatchSimulation();
   const styles = [getTeamStyle(match.home), getTeamStyle(match.away)];
   const drawing = new MatchDrawing(document.createElement("canvas"), simulation, styles);
   simulation.onGoal = (side, point) => drawing.addRings(side, point);
   while (!simulation.isFinished) {
      simulation.step(0.02);
      drawing.update(0.02);
   }
   saveSampleResult(match, simulation.goals, drawing.getPicture());
}

function saveSampleResult(match, goals, picture) {
   match.isPlayed = true;
   match.homeGoals = goals[0];
   match.awayGoals = goals[1];
   model.data.pictures[match.number] = picture;
   model.data.table = createSampleTable();
}

function createSampleTable() {
   const rows = model.data.teams.map((team) => createSampleRow(team.name));
   return rows.sort(
      (a, b) =>
         b.points - a.points ||
         b.goalsFor - b.goalsAgainst - (a.goalsFor - a.goalsAgainst) ||
         b.goalsFor - a.goalsFor ||
         a.team.localeCompare(b.team, "nb"),
   );
}

function createSampleRow(teamName) {
   const row = { team: teamName, played: 0, wins: 0, draws: 0, losses: 0, goalsFor: 0, goalsAgainst: 0, points: 0 };
   for (const match of model.data.matches) {
      if (!match.isPlayed || (match.home !== teamName && match.away !== teamName)) continue;
      const isHome = match.home === teamName;
      const ownGoals = isHome ? match.homeGoals : match.awayGoals;
      const otherGoals = isHome ? match.awayGoals : match.homeGoals;
      row.played++;
      row.goalsFor += ownGoals;
      row.goalsAgainst += otherGoals;
      if (ownGoals > otherGoals) row.wins++;
      else if (ownGoals === otherGoals) row.draws++;
      else row.losses++;
   }
   row.points = row.wins * 3 + row.draws;
   return row;
}
