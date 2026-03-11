using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SnakeBattleRoyale.Apples;

namespace SnakeBattleRoyale.Collisions
{
    public interface ISnakeCollide
    {
        void Collided(String type);
    }
    public interface ISnakeCollideApple : ISnakeCollide
    {
        void Collided(Apple app);
    }
}
