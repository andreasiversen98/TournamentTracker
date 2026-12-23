const arenaWidth = 960;
const arenaHeight = 480;
const goalEdge = 126;
const matchLength = 30;
const startPositions = [[166, 240], [265, 100], [265, 380], [395, 240], [490, 120], [490, 360]];

class MatchSimulation {
   constructor(random = Math.random) {
      this.random = random;
      this.time = 0;
      this.goals = [0, 0];
      this.pause = 0;
      this.isFinished = false;
      this.players = [];
      this.move = null;
      this.onGoal = () => {};
      this.onMoveEnd = () => {};
      this.createPlayers(0);
      this.createPlayers(1);
      this.giveBall(this.random() < 0.5 ? 0 : 1);
      this.ball = { x: this.owner.x, y: this.owner.y };
   }

   createPlayers(side) {
      for (const [x, y] of startPositions) {
         const homeX = side === 0 ? x : arenaWidth - x;
         const isKeeper = x === startPositions[0][0];
         this.players.push({ side, isKeeper, homeX, homeY: y, x: homeX, y, angle: this.random() * 6 });
      }
   }

   giveBall(side) {
      this.owner = this.players.find((player) => player.side === side && player.homeY === 240 && !player.isKeeper);
      this.side = side;
      this.wait = 0.6;
   }

   step(seconds) {
      if (this.isFinished) return;
      this.time += seconds;
      this.movePlayers(seconds);

      if (this.pause > 0) {
         this.pause -= seconds;
         if (this.pause <= 0) this.giveBall(1 - this.side);
      } else if (this.owner) {
         this.carryBall(seconds);
      } else {
         this.flyBall(seconds);
      }

      if (this.time >= matchLength && !this.move?.isShot && this.pause <= 0) this.isFinished = true;
   }

   movePlayers(seconds) {
      const shift = (this.ball.x - arenaWidth / 2) * 0.4;
      for (const player of this.players) {
         player.angle += seconds * 1.6;
         if (player === this.move?.target) continue;

         if (player.isKeeper) {
            moveTowards(player, player.homeX, arenaHeight / 2 + (this.ball.y - arenaHeight / 2) * 0.4, 80 * seconds);
         } else if (player === this.owner) {
            const goalX = player.side === 0 ? arenaWidth - goalEdge - 90 : goalEdge + 90;
            moveTowards(player, goalX, player.y + (arenaHeight / 2 - player.y) * 0.3, 120 * seconds);
         } else {
            const x = player.homeX + shift + Math.cos(player.angle) * 28;
            const y = player.homeY + Math.sin(player.angle * 1.3) * 70;
            moveTowards(player, x, y, 130 * seconds);
         }
      }
   }

   carryBall(seconds) {
      moveTowards(this.ball, this.owner.x, this.owner.y, 380 * seconds);
      this.wait -= seconds;
      if (this.wait <= 0) this.sendBall();
   }

   sendBall() {
      const goalX = this.side === 0 ? arenaWidth - goalEdge : goalEdge;
      const isNearGoal = Math.abs(goalX - this.owner.x) < 460;
      const isShot = !this.owner.isKeeper && isNearGoal && this.random() < 0.6;
      const target = isShot ? { x: goalX, y: arenaHeight / 2 + (this.random() - 0.5) * 160 } : this.choosePlayer();
      const start = { x: this.ball.x, y: this.ball.y };
      const bend = {
         x: (start.x + target.x) / 2 + (this.random() - 0.5) * 300,
         y: (start.y + target.y) / 2 + (this.random() - 0.5) * 300,
      };
      const distance = Math.hypot(target.x - start.x, target.y - start.y);
      const duration = Math.max(0.3, distance / (isShot ? 640 : 420));
      this.move = { start, bend, target, isShot, duration, progress: 0 };
      this.owner = null;
   }

   choosePlayer() {
      const isStolen = this.random() < 0.2;
      const side = isStolen ? 1 - this.side : this.side;
      const choices = this.players.filter((player) => player.side === side && player !== this.owner && !player.isKeeper);
      return choices[Math.floor(this.random() * choices.length)];
   }

   flyBall(seconds) {
      const move = this.move;
      move.progress = Math.min(1, move.progress + seconds / move.duration);
      const rest = 1 - move.progress;
      this.ball.x = rest * rest * move.start.x + 2 * rest * move.progress * move.bend.x + move.progress * move.progress * move.target.x;
      this.ball.y = rest * rest * move.start.y + 2 * rest * move.progress * move.bend.y + move.progress * move.progress * move.target.y;
      if (move.progress === 1) this.endMove();
   }

   endMove() {
      const move = this.move;
      this.onMoveEnd(move, this.side);
      this.move = null;

      if (!move.isShot) {
         this.owner = move.target;
         this.side = move.target.side;
         this.wait = 0.2 + this.random() * 0.45;
      } else if (this.random() < 0.55) {
         this.goals[this.side]++;
         this.pause = 1.3;
         this.onGoal(this.side, move.target);
      } else {
         this.side = 1 - this.side;
         this.owner = this.players.find((player) => player.side === this.side && player.isKeeper);
         this.wait = 0.6;
      }
   }
}

function moveTowards(point, x, y, length) {
   const distance = Math.hypot(x - point.x, y - point.y);
   if (distance <= length || distance === 0) {
      point.x = x;
      point.y = y;
      return;
   }
   point.x += ((x - point.x) / distance) * length;
   point.y += ((y - point.y) / distance) * length;
}
