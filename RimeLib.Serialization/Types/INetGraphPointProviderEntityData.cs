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
	/// NetGraphPointProviderEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface INetGraphPointProviderEntityData :
		IBFUIGraphPointProviderData
	{
		/// <remarks>
		/// NetworkStat: 'NetworkPerfOverlayStat' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: -1574037064 in Glacier, Kingston.<br/>
		/// </remarks>
		NetworkPerfOverlayStat NetworkStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
