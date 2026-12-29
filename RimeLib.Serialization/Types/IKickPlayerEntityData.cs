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
	/// KickPlayerEntityData, declared in Casablanca, Glacier, Kingston, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Morrison.<br/>
	/// </remarks>
	public interface IKickPlayerEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of KickPlayerEntityData.KickReason, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca.<br/>
		/// SecureReason: 'SecureReason' from Glacier, Kingston.<br/>
		/// </remarks>
		public union KickReasonUnion(int, SecureReason);

		/// <remarks>
		/// KickReason: 'Int32' in Casablanca, 'SecureReason' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 209082678 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		KickReasonUnion KickReason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CanKickAdmin: 'Boolean' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		bool CanKickAdmin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReasonText: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string ReasonText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
