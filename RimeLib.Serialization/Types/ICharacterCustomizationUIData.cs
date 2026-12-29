///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// CharacterCustomizationUIData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface ICharacterCustomizationUIData
	{
		/// <remarks>
		/// HeadBlendUIValue: 'HeadBlendUIValue' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { HeadBlendWeights: { x: 0.0, y: 0.0, z: 0.0 }, UXPosition: { x: 0.0, y: 0.0 }, Head2Hash: 0, Head3Hash: 0, Head1Hash: 0 } in Morrison.<br/>
		/// </remarks>
		IHeadBlendUIValue HeadBlendUIValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresetUIValuesList: 'PresetUIValue[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPresetUIValue> PresetUIValuesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorUIValuesList: 'ColorUIValue[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IColorUIValue> ColorUIValuesList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
