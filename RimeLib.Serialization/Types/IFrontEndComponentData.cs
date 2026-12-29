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
	/// FrontEndComponentData, declared in DAI, Havana, PVZGW1, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Havana, PVZGW1, Venice, Warsaw.<br/>
	/// </remarks>
	public interface IFrontEndComponentData :
		IUIComponentData
	{
		/// <remarks>
		/// Groups: 'UIStreamInstallGroup[]' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<IUIStreamInstallGroup> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BecomeLegendaryTimeOutTime: 'Int32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 30 in Havana.<br/>
		/// </remarks>
		int BecomeLegendaryTimeOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
