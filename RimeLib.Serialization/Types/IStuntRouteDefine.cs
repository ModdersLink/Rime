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
	/// StuntRouteDefine, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IStuntRouteDefine :
		IAsset
	{
		/// <remarks>
		/// assignment: 'PositionAssignmentDefine' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IPositionAssignmentDefine? assignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// stuntRouteType: 'StuntRouteType' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: -1 in Madden26.<br/>
		/// </remarks>
		StuntRouteType stuntRouteType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
