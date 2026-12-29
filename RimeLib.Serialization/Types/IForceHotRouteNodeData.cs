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
	/// ForceHotRouteNodeData, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IForceHotRouteNodeData :
		IFootballTaskNodeData
	{
		/// <remarks>
		/// PlayerIndex: 'BTBlackboardVarBindingData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IBTBlackboardVarBindingData PlayerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HotRoute: 'HotRouteType' in Madden26.<br/>
		/// Flags: Blittable in Madden26.<br/>
		/// Default: 0 in Madden26.<br/>
		/// </remarks>
		HotRouteType HotRoute
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
