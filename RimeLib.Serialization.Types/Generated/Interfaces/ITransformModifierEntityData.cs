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

/// <summary>TransformModifierEntityData, in Havana, Venice, Warsaw.</summary>
public interface ITransformModifierEntityData : IEntityData
{
	ModifierAxis Forward { get; set; }
	LinearTransform In { get; set; }
	bool InvertForward { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertFullTransform { get; set; }
	bool InvertLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool InvertTranslation { get; set; }
	bool InvertUp { get; set; }
	ModifierAxis Left { get; set; }
	Realm Realm { get; set; }
	ModifierAxis Up { get; set; }
}
