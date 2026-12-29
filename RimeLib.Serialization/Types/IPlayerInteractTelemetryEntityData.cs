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
	/// PlayerInteractTelemetryEntityData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IPlayerInteractTelemetryEntityData :
		IEntityData
	{
		/// <remarks>
		/// Status: 'CString' in Beyond.<br/>
		/// Flags: LayoutImmutable in Beyond.<br/>
		/// Default: "" in Beyond.<br/>
		/// </remarks>
		string Status
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemType: 'BeyondTelemetryEventPlayerInteractItemType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		BeyondTelemetryEventPlayerInteractItemType ItemType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
