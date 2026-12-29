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
	/// LinkedChevronData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface ILinkedChevronData
	{
		/// <remarks>
		/// ChevronSpline: 'BezierArray' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Beziers: null } in Excalibur.<br/>
		/// </remarks>
		IBezierArray ChevronSpline
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedProperties: 'GameModeLinkedChevronProperties' in Excalibur.<br/>
		/// Flags: Blittable in Excalibur.<br/>
		/// Default: { ArrowsDensity: 1.0, ArrowsStartPercentage: 0.0, ArrowsEndPercentage: 100.0, HideChevronOnLastCheckpoint: false, ShowChevronArrows: false } in Excalibur.<br/>
		/// </remarks>
		IGameModeLinkedChevronProperties LinkedProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
