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
	/// TargetingTargetFinderBestOfWeightData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ITargetingTargetFinderBestOfWeightData :
		ITargetingTargetFinderWeightData
	{
		/// <remarks>
		/// Weights: 'TargetingTargetFinderWeightData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ITargetingTargetFinderWeightData?> Weights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
