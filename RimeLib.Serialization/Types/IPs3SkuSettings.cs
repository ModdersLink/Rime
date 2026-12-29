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
	/// Ps3SkuSettings, declared in DAI, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in DAI, MOHW, Venice.<br/>
	/// </remarks>
	public interface IPs3SkuSettings
	{
		/// <remarks>
		/// TitleId: 'CString' in DAI, MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: "" in DAI, MOHW, Venice.<br/>
		/// </remarks>
		string TitleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpId: 'CString' in DAI, MOHW, Venice.<br/>
		/// Flags: LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: "" in DAI, MOHW, Venice.<br/>
		/// </remarks>
		string SpId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicketingServiceId: 'Ps3ServiceId' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { ServiceIdSpId: "", ServiceIdTitleId: "" } in DAI.<br/>
		/// </remarks>
		IPs3ServiceId TicketingServiceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GrantsOnlinePass: 'Boolean' in DAI, MOHW, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI, MOHW, Venice.<br/>
		/// Default: false in DAI, Venice.<br/>
		/// </remarks>
		bool GrantsOnlinePass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
