const maxAttempts = 400;

function createMissingPictures() {
   for (const match of model.data.matches) {
      if (match.isPlayed && !model.data.pictures[match.number]) {
         model.data.pictures[match.number] = createPicture(match);
      }
   }
}

function createPicture(match) {
   const seed = findSeed(match);
   if (seed === null) return "";
   const simulation = new MatchSimulation(createRandom(seed));
   const styles = [getTeamStyle(match.home), getTeamStyle(match.away)];
   const drawing = new MatchDrawing(document.createElement("canvas"), simulation, styles);
   simulation.onGoal = (side, point) => drawing.addRings(side, point);
   while (!simulation.isFinished) {
      simulation.step(0.02);
      drawing.update(0.02);
   }
   return drawing.getPicture();
}

function findSeed(match) {
   for (let attempt = 0; attempt < maxAttempts; attempt++) {
      const seed = Math.floor(Math.random() * 1000000000);
      const simulation = new MatchSimulation(createRandom(seed));
      while (!simulation.isFinished) simulation.step(0.02);
      const [homeGoals, awayGoals] = simulation.goals;
      if (homeGoals === match.homeGoals && awayGoals === match.awayGoals) return seed;
   }
   return null;
}

function createRandom(seed) {
   let state = seed;
   return () => {
      state = (state + 0x6d2b79f5) | 0;
      let value = Math.imul(state ^ (state >>> 15), 1 | state);
      value = (value + Math.imul(value ^ (value >>> 7), 61 | value)) ^ value;
      return ((value ^ (value >>> 14)) >>> 0) / 4294967296;
   };
}
