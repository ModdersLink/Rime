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
	/// GameplayInfoSplinesData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGameplayInfoSplinesData :
		IGameplayInfoData
	{
		/// <remarks>
		/// Beziers: 'DistanceMappedCubicBezier[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IDistanceMappedCubicBezier> Beziers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
