using System;
using System.Collections.Generic;

namespace SchoolMinecraft
{
	public sealed class MinecraftPhysics
	{
		public const double TickSeconds = 0.05;

		public DVec position;

		public DVec velocity;

		public DVec lastMovement;

		public bool onGround;

		public bool sprinting;

		public bool flying;

		public bool swimming;

		public bool gliding;

		public bool crouching;

		public bool horizontalCollision;

		public bool verticalCollision;

		public bool minorHorizontalCollision;

		public bool creative;

		public bool spectator;

		public bool canSprint = true;

		public PlayerPose pose;

		public double fallDistance;

		public int jumpDelay;

		public int sprintTrigger;

		public int flightTrigger;

		public int ticks;

		public float exhaustionThisTick;

		public float fallDamageThisTick;

		public float flyIntoWallDamageThisTick;

		public float landingFallDistanceThisTick;

		public MinecraftAttributes attributes = new MinecraftAttributes();

		public MinecraftEnvironment environment = new MinecraftEnvironment();

		private MinecraftInput previousInput;

		private readonly List<DBox> shapes = new List<DBox>();

		private readonly List<float> stepCandidates = new List<float>();

		private readonly List<double> detailedCoordinates = new List<double>();

		private static readonly float[] sine = CreateSine();

		public double Height
		{
			get
			{
				if (pose != PlayerPose.Standing)
				{
					if (pose != PlayerPose.Crouching)
					{
						return 0.6000000238418579;
					}
					return 1.5;
				}
				return 1.7999999523162842;
			}
		}

		public float EyeHeight
		{
			get
			{
				if (pose != PlayerPose.Standing)
				{
					if (pose != PlayerPose.Crouching)
					{
						return 0.4f;
					}
					return 1.27f;
				}
				return 1.62f;
			}
		}

		public DBox Bounds => BoxAt(position, Height);

		public float MovementSpeed
		{
			get
			{
				double num = attributes.movementSpeed - environment.frostSlowdown;
				num *= 1.0 + 0.20000000298023224 * (double)attributes.speedLevel;
				num *= 1.0 + -0.15000000596046448 * (double)attributes.slownessLevel;
				if (sprinting)
				{
					num *= 1.300000011920929;
				}
				return F32(Clamp(num, 0.0, 1024.0));
			}
		}

		public static DBox BoxAt(DVec feet, double height)
		{
			return new DBox(feet + new DVec(-0.30000001192092896, 0.0, -0.30000001192092896), feet + new DVec(0.30000001192092896, height, 0.30000001192092896));
		}

		private static float[] CreateSine()
		{
			float[] array = new float[65536];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (float)Math.Sin((double)i / (32768.0 / Math.PI));
			}
			return array;
		}

		public static float Sin(double a)
		{
			return sine[(int)((long)(a * (32768.0 / Math.PI)) & 0xFFFF)];
		}

		public static float Cos(double a)
		{
			return sine[(int)((long)(a * (32768.0 / Math.PI) + 16384.0) & 0xFFFF)];
		}

		private static double Clamp(double v, double lo, double hi)
		{
			return Math.Min(Math.Max(v, lo), hi);
		}

		public static float ModifiedFriction(float f, float modifier)
		{
			return F32(Clamp(F32(1f - F32(F32(1f - f) * modifier)), 0.0, 1.0));
		}

		private static float F32(double value)
		{
			return BitConverter.ToSingle(BitConverter.GetBytes((float)value), 0);
		}

		public static DVec ModifyInput(MinecraftInput input, float multiplier, float crouchMultiplier = 1f)
		{
			float num = (input.right ? 1 : 0) - (input.left ? 1 : 0);
			float num2 = (input.forward ? 1 : 0) - (input.backward ? 1 : 0);
			float num3 = F32(Math.Sqrt(F32(F32(num * num) + F32(num2 * num2))));
			if (num3 == 0f)
			{
				return default;
			}
			num = F32(num / num3);
			num2 = F32(num2 / num3);
			num = F32(num * 0.98f);
			num2 = F32(num2 * 0.98f);
			num = F32(num * multiplier);
			num2 = F32(num2 * multiplier);
			num = F32(num * crouchMultiplier);
			num2 = F32(num2 * crouchMultiplier);
			num3 = F32(Math.Sqrt(F32(F32(num * num) + F32(num2 * num2))));
			if (num3 == 0f)
			{
				return default;
			}
			float num4 = F32(1f / num3);
			float num5 = F32(num * num4);
			float num6 = F32(num2 * num4);
			float num7 = Math.Abs(num5);
			float num8 = Math.Abs(num6);
			float num9 = F32((num8 > num7) ? (num7 / num8) : (num8 / num7));
			float num10 = Math.Min(F32(num3 * F32(Math.Sqrt(F32(1f + F32(num9 * num9))))), 1f);
			return new DVec(F32(num5 * num10), 0.0, F32(num6 * num10));
		}

		public static DVec Relative(DVec input, float speed, float unityYaw)
		{
			if (input.LengthSquared < 1E-07)
			{
				return default;
			}
			if (input.LengthSquared > 1.0)
			{
				input *= 1.0 / Math.Sqrt(input.LengthSquared);
			}
			input *= (double)speed;
			float num = (0f - unityYaw) * (MathF.PI / 180f);
			float num2 = Sin(num);
			float num3 = Cos(num);
			return new DVec(input.x * (double)num3 - input.z * (double)num2, input.y, input.z * (double)num3 + input.x * (double)num2);
		}

		public bool Fits(IMinecraftCollisionWorld world, double height)
		{
			return !Collides(world, BoxAt(position, height).Deflate(1E-07));
		}

		private bool Collides(IMinecraftCollisionWorld world, DBox box)
		{
			shapes.Clear();
			world.GetShapes(box, shapes);
			foreach (DBox shape in shapes)
			{
				if (box.Intersects(shape))
				{
					return true;
				}
			}
			return false;
		}

		public void Tick(MinecraftInput input, IMinecraftCollisionWorld world)
		{
			ticks++;
			exhaustionThisTick = (fallDamageThisTick = (flyIntoWallDamageThisTick = (landingFallDistanceThisTick = 0f)));
			if (sprintTrigger > 0)
			{
				sprintTrigger--;
			}
			if (flightTrigger > 0)
			{
				flightTrigger--;
			}
			if (jumpDelay > 0)
			{
				jumpDelay--;
			}
			if (!creative && !spectator)
			{
				flying = false;
			}
			if (spectator)
			{
				flying = true;
			}
			bool flag = environment.fluid == FluidKind.Water;
			swimming = ((!flying && sprinting) & flag) && (swimming || environment.eyesInWater);
			crouching = !flying && !swimming && Fits(world, 1.5) && (previousInput.sneak || !Fits(world, 1.7999999523162842));
			bool flag2 = pose == PlayerPose.Swimming && !swimming;
			bool flag3 = input.forward && !input.backward;
			bool flag4 = previousInput.forward && !previousInput.backward;
			bool flag5 = attributes.usingItem && !attributes.itemAllowsSprint;
			bool flag6 = !attributes.blindness && (canSprint || creative || spectator) && (flying || !flag || environment.eyesInWater);
			if ((previousInput.sneak | flag5) || input.backward)
			{
				sprintTrigger = 0;
			}
			if ((!sprinting & flag3 & flag6) && !flag5 && (!gliding || environment.eyesInWater) && (!(crouching | flag2) || environment.eyesInWater))
			{
				if (!flag4)
				{
					if (sprintTrigger > 0)
					{
						sprinting = true;
					}
					else
					{
						sprintTrigger = 7;
					}
				}
				if (input.sprint)
				{
					sprinting = true;
				}
			}
			bool num;
			if (sprinting)
			{
				if (!swimming)
				{
					if (!flag6 || !flag3)
					{
						goto IL_02d9;
					}
					if (horizontalCollision)
					{
						num = !minorHorizontalCollision;
						goto IL_02d7;
					}
				}
				else
				{
					if ((!canSprint && !creative) || attributes.blindness || !flag)
					{
						goto IL_02d9;
					}
					if (!flag3 && !onGround)
					{
						num = !input.sneak;
						goto IL_02d7;
					}
				}
			}
			goto IL_02e0;
			IL_02e0:
			bool flag7 = false;
			if (creative && !spectator && input.jump && !previousInput.jump)
			{
				if (flightTrigger == 0)
				{
					flightTrigger = 7;
				}
				else if (!swimming)
				{
					flying = !flying;
					flag7 = true;
					flightTrigger = 0;
					if (flying && onGround)
					{
						Jump(input);
					}
				}
			}
			if (input.jump && !previousInput.jump && !flag7 && !onGround && !environment.climbable && !flying && !flag && attributes.elytraEquipped && attributes.levitationLevel == 0)
			{
				gliding = true;
			}
			if (((onGround || flying) | flag) || !attributes.elytraEquipped || attributes.levitationLevel > 0)
			{
				gliding = false;
			}
			if (flag && input.sneak && !flying)
			{
				velocity.y -= 0.03999999910593033;
			}
			if (flying)
			{
				velocity.y += F32(F32((float)((input.jump ? 1 : 0) - (input.sneak ? 1 : 0)) * attributes.flyingSpeed) * 3f);
			}
			if (velocity.HorizontalSquared < 9E-06)
			{
				velocity.x = 0.0;
				velocity.z = 0.0;
			}
			if (Math.Abs(velocity.y) < 0.003)
			{
				velocity.y = 0.0;
			}
			if (input.jump && !flying)
			{
				if (environment.fluid != FluidKind.None && environment.fluidDepth > 0.4)
				{
					velocity.y += 0.03999999910593033;
				}
				else if ((onGround || (flag && environment.fluidDepth > 0.0)) && jumpDelay == 0)
				{
					Jump(input);
					jumpDelay = 10;
				}
			}
			else
			{
				jumpDelay = 0;
			}
			float multiplier = (attributes.usingItem ? attributes.itemUseMultiplier : 1f);
			DVec input2 = ModifyInput(input, multiplier, (crouching | flag2) ? attributes.sneakingSpeed : 1f);
			double num2 = ((attributes.slowFalling && velocity.y <= 0.0) ? Math.Min(attributes.gravity, 0.01) : attributes.gravity);
			if ((attributes.slowFalling || attributes.levitationLevel > 0 || flying || environment.climbable) | flag)
			{
				fallDistance = 0.0;
			}
			if (!flying)
			{
				velocity += environment.flow;
			}
			DVec dVec = position;
			double y = velocity.y;
			bool num3 = environment.fluid != FluidKind.None && !flying;
			if (swimming)
			{
				double num4 = 0f - Sin(input.pitch * (MathF.PI / 180f));
				if (num4 <= 0.0 || input.jump || environment.waterAtSwimHeight)
				{
					velocity.y += (num4 - velocity.y) * ((num4 < -0.2) ? 0.085 : 0.06);
				}
			}
			float movementSpeed = MovementSpeed;
			if (num3)
			{
				bool falling = velocity.y <= 0.0;
				float num5 = (sprinting ? 0.9f : 0.8f);
				float num6 = 0.02f;
				float num7 = attributes.waterEfficiency * (onGround ? 1f : 0.5f);
				if (flag && num7 > 0f)
				{
					num5 += (0.54600006f - num5) * num7;
					num6 += (movementSpeed - num6) * num7;
				}
				if (flag && attributes.dolphinsGrace)
				{
					num5 = 0.96f;
				}
				velocity += Relative(input2, flag ? num6 : 0.02f, input.yaw);
				Move(velocity, input, world, num2);
				if (flag)
				{
					if (horizontalCollision && environment.climbable)
					{
						velocity.y = 0.2;
					}
					velocity = FluidGravity(velocity.Multiply(num5, 0.800000011920929, num5), num2, falling);
				}
				else
				{
					velocity = ((environment.fluidDepth <= 0.4) ? FluidGravity(velocity.Multiply(0.5, 0.800000011920929, 0.5), num2, falling) : (velocity * 0.5));
					velocity.y -= num2 / 4.0;
				}
				DVec d = new DVec(velocity.x, velocity.y + 0.6000000238418579 - position.y + dVec.y, velocity.z);
				if (horizontalCollision && !Collides(world, Bounds.Move(d)))
				{
					velocity.y = 0.30000001192092896;
				}
			}
			else if (gliding && !environment.climbable)
			{
				double num8 = Math.Sqrt(velocity.HorizontalSquared);
				velocity = Glide(velocity, input.yaw, input.pitch, num2);
				Move(velocity, input, world, num2);
				if (horizontalCollision)
				{
					flyIntoWallDamageThisTick += Math.Max(0f, (float)((num8 - Math.Sqrt(velocity.HorizontalSquared)) * 10.0 - 3.0));
				}
			}
			else
			{
				float num9 = (onGround ? ModifiedFriction(environment.friction, attributes.frictionModifier) : 1f);
				float speed = ((!onGround) ? (flying ? (attributes.flyingSpeed * (sprinting ? 2f : 1f)) : (sprinting ? 0.025999999f : 0.02f)) : (((double)num9 > 0.6) ? F32(movementSpeed * F32(0.21600002f / F32(F32(num9 * num9) * num9))) : movementSpeed));
				velocity += Relative(input2, speed, input.yaw);
				if (environment.climbable && !flying)
				{
					velocity.x = Clamp(velocity.x, -0.15000000596046448, 0.15000000596046448);
					velocity.z = Clamp(velocity.z, -0.15000000596046448, 0.15000000596046448);
					velocity.y = Math.Max(velocity.y, -0.15000000596046448);
					if (input.sneak && !environment.scaffolding && velocity.y < 0.0)
					{
						velocity.y = 0.0;
					}
				}
				Move(velocity, input, world, num2);
				if ((horizontalCollision || input.jump) && environment.climbable && !flying)
				{
					velocity.y = 0.2;
				}
				if (attributes.levitationLevel > 0)
				{
					velocity.y += (0.05 * (double)attributes.levitationLevel - velocity.y) * 0.2;
				}
				else
				{
					velocity.y -= num2;
				}
				float num10 = F32(num9 * ModifiedFriction(0.91f, attributes.airDragModifier));
				velocity = velocity.Multiply(num10, ModifiedFriction(0.98f, attributes.airDragModifier), num10);
			}
			if (flying)
			{
				velocity.y = y * 0.6;
				if (onGround && !spectator)
				{
					flying = false;
				}
			}
			if (onGround)
			{
				gliding = false;
			}
			lastMovement = position - dVec;
			if (!creative && !spectator)
			{
				int num11 = (int)Math.Floor((float)Math.Sqrt((swimming || environment.eyesInWater) ? lastMovement.LengthSquared : lastMovement.HorizontalSquared) * 100f + 0.5f);
				if (flag)
				{
					exhaustionThisTick += 0.01f * (float)num11 * 0.01f;
				}
				else if (onGround && sprinting)
				{
					exhaustionThisTick += 0.1f * (float)num11 * 0.01f;
				}
			}
			UpdatePose(input, world);
			previousInput = input;
			return;
			IL_02d7:
			if (num)
			{
				goto IL_02d9;
			}
			goto IL_02e0;
			IL_02d9:
			sprinting = false;
			goto IL_02e0;
		}

		private void Jump(MinecraftInput input)
		{
			float num = attributes.jumpStrength * environment.jumpFactor + 0.1f * (float)attributes.jumpBoost;
			if (!(num <= 1E-05f))
			{
				velocity.y = Math.Max(num, velocity.y);
				if (sprinting)
				{
					float num2 = (0f - input.yaw) * (MathF.PI / 180f);
					velocity += new DVec((double)(0f - Sin(num2)) * 0.2, 0.0, (double)Cos(num2) * 0.2);
				}
				if (!creative)
				{
					exhaustionThisTick += (sprinting ? 0.2f : 0.05f);
				}
			}
		}

		private void UpdatePose(MinecraftInput input, IMinecraftCollisionWorld world)
		{
			if (Fits(world, 0.6000000238418579))
			{
				PlayerPose playerPose = (swimming ? PlayerPose.Swimming : (gliding ? PlayerPose.FallFlying : ((input.sneak && !flying) ? PlayerPose.Crouching : PlayerPose.Standing)));
				double height = playerPose switch
				{
					PlayerPose.Crouching => 1.5f, 
					PlayerPose.Standing => 1.8f, 
					_ => 0.6f, 
				};
				pose = ((spectator || Fits(world, height)) ? playerPose : (Fits(world, 1.5) ? PlayerPose.Crouching : PlayerPose.Swimming));
			}
		}

		private DVec FluidGravity(DVec v, double gravity, bool falling)
		{
			if (gravity != 0.0 && !sprinting)
			{
				v.y = ((falling && Math.Abs(v.y - 0.005) >= 0.003 && Math.Abs(v.y - gravity / 16.0) < 0.003) ? (-0.003) : (v.y - gravity / 16.0));
			}
			return v;
		}

		public static DVec Glide(DVec v, float yaw, float pitch, double gravity)
		{
			float num = pitch * (MathF.PI / 180f);
			float num2 = F32(yaw * (MathF.PI / 180f));
			DVec dVec = new DVec(F32(Sin(num2) * Cos(num)), 0f - Sin(num), F32(Cos(num2) * Cos(num)));
			double num3 = Math.Sqrt(dVec.HorizontalSquared);
			double num4 = Math.Sqrt(v.HorizontalSquared);
			double num5 = Math.Pow(Math.Cos(num), 2.0);
			v.y += gravity * (-1.0 + num5 * 0.75);
			if (v.y < 0.0 && num3 > 0.0)
			{
				double num6 = v.y * -0.1 * num5;
				v += new DVec(dVec.x * num6 / num3, num6, dVec.z * num6 / num3);
			}
			if (num < 0f && num3 > 0.0)
			{
				double num7 = num4 * (double)(0f - Sin(num)) * 0.04;
				v += new DVec((0.0 - dVec.x) * num7 / num3, num7 * 3.2, (0.0 - dVec.z) * num7 / num3);
			}
			if (num3 > 0.0)
			{
				v += new DVec((dVec.x / num3 * num4 - v.x) * 0.1, 0.0, (dVec.z / num3 * num4 - v.z) * 0.1);
			}
			return v.Multiply(0.9900000095367432, 0.9800000190734863, 0.9900000095367432);
		}

		private bool CanFall(IMinecraftCollisionWorld world, double x, double z, double height)
		{
			DBox bounds = Bounds;
			return !Collides(world, new DBox(new DVec(bounds.min.x + x + 1E-07, bounds.min.y - height - 1E-07, bounds.min.z + z + 1E-07), new DVec(bounds.max.x + x - 1E-07, bounds.min.y, bounds.max.z + z - 1E-07)));
		}

		public void Move(DVec delta, MinecraftInput input, IMinecraftCollisionWorld world, double gravity = 0.08)
		{
			if (spectator)
			{
				position += delta;
				onGround = (horizontalCollision = (verticalCollision = false));
				return;
			}
			if (environment.web)
			{
				delta = delta.Multiply(0.25, 0.05000000074505806, 0.25);
				velocity = default;
			}
			else if (environment.powderSnow)
			{
				delta = delta.Multiply(0.8999999761581421, 1.5, 0.8999999761581421);
				velocity = default;
			}
			if (!flying && delta.y <= 0.0 && input.sneak && (onGround || (fallDistance < (double)attributes.stepHeight && !CanFall(world, 0.0, 0.0, (double)attributes.stepHeight - fallDistance))))
			{
				double num = (double)Math.Sign(delta.x) * 0.05;
				double num2 = (double)Math.Sign(delta.z) * 0.05;
				while (delta.x != 0.0 && CanFall(world, delta.x, 0.0, attributes.stepHeight))
				{
					delta.x = ((Math.Abs(delta.x) <= 0.05) ? 0.0 : (delta.x - num));
				}
				while (delta.z != 0.0 && CanFall(world, 0.0, delta.z, attributes.stepHeight))
				{
					delta.z = ((Math.Abs(delta.z) <= 0.05) ? 0.0 : (delta.z - num2));
				}
				while (delta.x != 0.0 && delta.z != 0.0 && CanFall(world, delta.x, delta.z, attributes.stepHeight))
				{
					delta.x = ((Math.Abs(delta.x) <= 0.05) ? 0.0 : (delta.x - num));
					delta.z = ((Math.Abs(delta.z) <= 0.05) ? 0.0 : (delta.z - num2));
				}
			}
			DBox bounds = Bounds;
			shapes.Clear();
			world.GetShapes(bounds.Expand(delta).Expand(new DVec(0.0, attributes.stepHeight, 0.0)), shapes);
			DVec dVec = Resolve(bounds, delta, shapes);
			bool flag = delta.y != dVec.y && delta.y < 0.0;
			if (attributes.stepHeight > 0f && (flag || onGround) && (delta.x != dVec.x || delta.z != dVec.z))
			{
				DBox box = (flag ? bounds.Move(new DVec(0.0, dVec.y, 0.0)) : bounds);
				stepCandidates.Clear();
				foreach (DBox shape in shapes)
				{
					if (shape.detail != null)
					{
						detailedCoordinates.Clear();
						shape.detail.GetStepCoordinates(detailedCoordinates);
						foreach (double detailedCoordinate in detailedCoordinates)
						{
							AddStep((float)(detailedCoordinate - box.min.y), (float)dVec.y);
						}
					}
					else
					{
						AddStep((float)(shape.min.y - box.min.y), (float)dVec.y);
						AddStep((float)(shape.max.y - box.min.y), (float)dVec.y);
					}
				}
				stepCandidates.Sort();
				foreach (float stepCandidate in stepCandidates)
				{
					DVec dVec2 = Resolve(box, new DVec(delta.x, stepCandidate, delta.z), shapes);
					if (dVec2.HorizontalSquared > dVec.HorizontalSquared)
					{
						dVec2.y -= bounds.min.y - box.min.y;
						dVec = dVec2;
						break;
					}
				}
			}
			if (fallDistance != 0.0 && dVec.LengthSquared >= 1.0 && world is IMinecraftFallResetWorld minecraftFallResetWorld && minecraftFallResetWorld.ResetsFallDistance(position, dVec))
			{
				fallDistance = 0.0;
			}
			if (dVec.LengthSquared > 1E-07 || delta.LengthSquared - dVec.LengthSquared < 1E-07)
			{
				position += dVec;
			}
			bool flag2 = Math.Abs(delta.x - dVec.x) >= 1E-05;
			bool flag3 = Math.Abs(delta.z - dVec.z) >= 1E-05;
			horizontalCollision = flag2 | flag3;
			verticalCollision = delta.y != dVec.y;
			onGround = verticalCollision && delta.y < 0.0;
			DVec dVec3 = Relative(ModifyInput(input, 1f), 1f, input.yaw);
			minorHorizontalCollision = horizontalCollision && dVec3.HorizontalSquared >= 1E-05 && dVec.HorizontalSquared >= 1E-05 && Math.Acos(Clamp((dVec3.x * dVec.x + dVec3.z * dVec.z) / Math.Sqrt(dVec3.HorizontalSquared * dVec.HorizontalSquared), -1.0, 1.0)) < 0.13962633907794952;
			if (onGround)
			{
				landingFallDistanceThisTick = Math.Max(landingFallDistanceThisTick, (float)fallDistance);
				if (!creative && !flying && !environment.powderSnow && environment.bounce == 0f && environment.fluid == FluidKind.None)
				{
					fallDamageThisTick += Math.Max(0f, (float)Math.Floor(fallDistance + 1E-06 - attributes.safeFallDistance));
				}
				fallDistance = 0.0;
			}
			else if (dVec.y < 0.0)
			{
				fallDistance -= dVec.y;
			}
			double num3 = (input.sneak ? 0f : attributes.bounciness);
			if (flag2)
			{
				velocity.x *= 0.0 - num3;
			}
			if (flag3)
			{
				velocity.z *= 0.0 - num3;
			}
			if (verticalCollision)
			{
				if (onGround)
				{
					num3 = ((0.0 - velocity.y > gravity && !input.sneak) ? Math.Max(num3, environment.bounce) : 0.0);
				}
				double num4 = ((num3 > 0.0 && velocity.y != 0.0) ? (dVec.y / velocity.y) : 0.0);
				double num5 = ((num3 > 0.0) ? (1.0 + num4 * (double)(ModifiedFriction(0.98f, attributes.airDragModifier) - 1f)) : 1.0);
				velocity.y = (num4 * gravity - velocity.y) * num5 * num3;
			}
			float num6 = environment.speedFactor + attributes.movementEfficiency * (1f - environment.speedFactor);
			velocity.x *= num6;
			velocity.z *= num6;
		}

		private void AddStep(float step, float skip)
		{
			if (step >= 0f && step <= attributes.stepHeight && step != skip && !stepCandidates.Contains(step))
			{
				stepCandidates.Add(step);
			}
		}

		public static DVec Resolve(DBox box, DVec delta, IList<DBox> shapes)
		{
			DVec dVec = default;
			bool flag = Math.Abs(delta.x) < Math.Abs(delta.z);
			for (int i = 0; i < 3; i++)
			{
				int axis = ((i == 0) ? 1 : ((i == 1 == flag) ? 2 : 0));
				double num = delta.Get(axis);
				DBox box2 = box.Move(dVec);
				foreach (DBox shape in shapes)
				{
					num = ClipAxis(box2, shape, axis, num);
				}
				dVec.Set(axis, num);
			}
			return dVec;
		}

		public static double ClipAxis(DBox box, DBox obstacle, int axis, double amount)
		{
			if (Math.Abs(amount) < 1E-07)
			{
				return 0.0;
			}
			if (obstacle.detail != null)
			{
				return obstacle.detail.ClipAxis(box, axis, amount);
			}
			for (int i = 0; i < 3; i++)
			{
				if (i != axis && (box.max.Get(i) <= obstacle.min.Get(i) + 1E-07 || box.min.Get(i) >= obstacle.max.Get(i) - 1E-07))
				{
					return amount;
				}
			}
			if (amount > 0.0 && box.max.Get(axis) <= obstacle.min.Get(axis) + 1E-07)
			{
				return Math.Min(amount, obstacle.min.Get(axis) - box.max.Get(axis));
			}
			if (amount < 0.0 && box.min.Get(axis) >= obstacle.max.Get(axis) - 1E-07)
			{
				return Math.Max(amount, obstacle.max.Get(axis) - box.min.Get(axis));
			}
			return amount;
		}

		public void Knockback(double power, double fromX, double fromZ)
		{
			power *= (double)(1f - attributes.knockbackResistance);
			double num = Math.Sqrt(fromX * fromX + fromZ * fromZ);
			if (!(power <= 0.0) && !(num < 1E-05))
			{
				velocity = new DVec(velocity.x / 2.0 - fromX / num * power, onGround ? Math.Min(0.4, velocity.y / 2.0 + power) : velocity.y, velocity.z / 2.0 - fromZ / num * power);
			}
		}
	}
}
