///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>BlurEffectData, in Havana, Venice, Warsaw.</summary>
public interface IBlurEffectData : IEbxSerializable
{
	float BulletFalloffSpeed { get; set; }
	float BulletStrength { get; set; }
	float DispersionStrength { get; set; }
	float DispersionThreshhold { get; set; }
	float ExplosionFalloffSpeed { get; set; }
	float ExplosionStrength { get; set; }
}
