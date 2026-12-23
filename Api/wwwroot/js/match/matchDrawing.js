const arenaColor = "#151126";

class MatchDrawing {
   constructor(canvas, simulation, styles) {
      this.simulation = simulation;
      this.styles = styles;
      this.context = prepareCanvas(canvas);
      this.trail = document.createElement("canvas");
      this.trailContext = prepareCanvas(this.trail);
      this.trailContext.fillStyle = arenaColor;
      this.trailContext.fillRect(0, 0, arenaWidth, arenaHeight);
      this.trailContext.globalCompositeOperation = "screen";
      this.rings = [];
      this.lastBall = { ...simulation.ball };
      simulation.onMoveEnd = (move, side) => this.addPetal(move, side);
   }

   addPetal(move, side) {
      const context = this.trailContext;
      context.fillStyle = this.styles[side].color;
      context.globalAlpha = move.isShot ? 0.6 : 0.26;
      context.beginPath();
      context.moveTo(move.start.x, move.start.y);
      context.quadraticCurveTo(move.bend.x, move.bend.y, move.target.x, move.target.y);
      context.fill();
      context.globalAlpha = 1;
   }

   addRings(side, point) {
      for (let i = 1; i <= 5; i++) {
         this.rings.push({ side, x: point.x, y: point.y, size: 0, maxSize: i * 21, age: -i * 0.1 });
      }
   }

   update(seconds) {
      const ball = this.simulation.ball;
      const context = this.trailContext;
      context.strokeStyle = this.styles[this.simulation.side].color;
      context.globalAlpha = this.simulation.owner ? 0.35 : 0.7;
      context.lineWidth = this.simulation.move?.isShot ? 1.6 : 1;
      context.beginPath();
      context.moveTo(this.lastBall.x, this.lastBall.y);
      context.lineTo(ball.x, ball.y);
      context.stroke();
      context.globalAlpha = 1;
      this.lastBall = { ...ball };

      for (const ring of this.rings) {
         ring.age += seconds;
         const progress = Math.min(1, Math.max(0, ring.age / 0.8));
         ring.size = ring.maxSize * (1 - (1 - progress) ** 3);
      }
   }

   draw() {
      this.drawPicture();
      const context = this.context;
      for (const player of this.simulation.players) {
         const style = this.styles[player.side];
         traceShape(context, style.shape, player.x, player.y, 13);
         context.fillStyle = arenaColor;
         context.fill();
         context.strokeStyle = style.color;
         context.lineWidth = 1.4;
         context.stroke();
         if (player.isKeeper) continue;
         traceShape(context, style.shape, player.x, player.y, 6);
         context.fillStyle = style.color;
         context.fill();
      }
      context.beginPath();
      context.arc(this.simulation.ball.x, this.simulation.ball.y, 5.5, 0, Math.PI * 2);
      context.fillStyle = "#ffffff";
      context.fill();
      context.fillRect(0, arenaHeight - 4, arenaWidth * Math.min(1, this.simulation.time / matchLength), 4);
   }

   drawPicture() {
      const context = this.context;
      context.drawImage(this.trail, 0, 0, arenaWidth, arenaHeight);
      this.styles.forEach((style, side) => {
         context.fillStyle = style.color;
         context.fillRect(side === 0 ? goalEdge - 1.5 : arenaWidth - goalEdge - 1.5, arenaHeight / 2 - 90, 3, 180);
      });
      for (const ring of this.rings) {
         const style = this.styles[ring.side];
         traceShape(context, style.shape, ring.x, ring.y, ring.size);
         context.strokeStyle = style.color;
         context.lineWidth = 1.2;
         context.stroke();
      }
   }

   getPicture() {
      for (const ring of this.rings) ring.size = ring.maxSize;
      this.drawPicture();
      return this.context.canvas.toDataURL("image/jpeg", 0.9);
   }
}

function prepareCanvas(canvas) {
   canvas.width = arenaWidth * 2;
   canvas.height = arenaHeight * 2;
   const context = canvas.getContext("2d");
   context.scale(2, 2);
   context.lineJoin = "round";
   return context;
}
