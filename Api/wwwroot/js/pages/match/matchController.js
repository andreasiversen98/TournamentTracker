let currentMatch = null;

function getSelectedMatch() {
   return model.data.matches.find((match) => match.number === model.viewState.arena.matchNumber);
}

function prepareMatch() {
   const canvas = document.getElementById("arenaCanvas");
   if (!canvas) return;
   const match = getSelectedMatch();
   const seed = chooseSeed();
   const simulation = new MatchSimulation(createRandom(seed));
   const drawing = new MatchDrawing(canvas, simulation, [getTeamStyle(match.home), getTeamStyle(match.away)]);
   simulation.onGoal = (side, point) => showGoal(side, point);
   currentMatch = { match, seed, simulation, drawing, isPaused: false, lastTime: 0, unusedTime: 0 };
   drawing.draw();
}

function playMatch() {
   model.viewState.arena.isPlaying = true;
   model.viewState.arena.message = "";
   setView();
   requestAnimationFrame(startClock);
}

function startClock(time) {
   currentMatch.lastTime = time;
   requestAnimationFrame(showFrame);
}

function showFrame(time) {
   if (!model.viewState.arena.isPlaying || currentMatch.isPaused) return;
   currentMatch.unusedTime += Math.min(0.1, (time - currentMatch.lastTime) / 1000);
   currentMatch.lastTime = time;
   while (currentMatch.unusedTime >= stepLength && !currentMatch.simulation.isFinished) {
      stepMatch();
      currentMatch.unusedTime -= stepLength;
   }
   currentMatch.drawing.draw();
   if (currentMatch.simulation.isFinished) endMatch();
   else requestAnimationFrame(showFrame);
}

function stepMatch() {
   currentMatch.simulation.step(stepLength);
   currentMatch.drawing.update(stepLength);
}

function showGoal(side, point) {
   const { match, simulation, drawing } = currentMatch;
   drawing.addRings(side, point);
   flashArena(drawing.styles[side].color);
   document.getElementById("score").textContent = simulation.goals.join(" – ");
   document.getElementById("arenaMessage").textContent = `${side === 0 ? match.home : match.away} scoret`;
}

function flashArena(color) {
   if (matchMedia("(prefers-reduced-motion: reduce)").matches) return;
   const flash = document.getElementById("flash");
   flash.style.backgroundColor = color;
   flash.animate([{ opacity: 0.4 }, { opacity: 0 }], { duration: 1000, easing: "ease-out" });
}

function togglePause() {
   currentMatch.isPaused = !currentMatch.isPaused;
   document.getElementById("pauseButton").textContent = currentMatch.isPaused ? "Fortsett" : "Pause";
   if (!currentMatch.isPaused) requestAnimationFrame(startClock);
}

function skipToEnd() {
   if (!model.viewState.arena.isPlaying) return;
   while (!currentMatch.simulation.isFinished) stepMatch();
   endMatch();
}

async function endMatch() {
   const { match, seed, simulation, drawing } = currentMatch;
   const arena = model.viewState.arena;
   const [homeGoals, awayGoals] = simulation.goals;
   arena.isPlaying = false;
   try {
      await postResult(match.number, homeGoals, awayGoals, seed);
      model.data.pictures[match.number] = drawing.getPicture();
      arena.message = "Kampen er slutt";
   } catch (error) {
      arena.message = error.message;
   }
   await refreshTournament();
}
