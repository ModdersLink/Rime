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
	/// AIFiringPatternBehaviorData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIFiringPatternBehaviorData :
		IAIWeaponFiringBehaviorData
	{
		/// <remarks>
		/// FiringPatternsList: 'AIFiringPatternConditional[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIFiringPatternConditional?> FiringPatternsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FiringPatterns: 'AIFiringPatternCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAIFiringPatternCollectionData? FiringPatterns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4f727d5b: 'AIFloatRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 0.0, Min: 0.0 } in Glacier.<br/>
		/// </remarks>
		IAIFloatRange _field_0x4f727d5b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x788c4863: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x788c4863
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xded285cc: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xded285cc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
