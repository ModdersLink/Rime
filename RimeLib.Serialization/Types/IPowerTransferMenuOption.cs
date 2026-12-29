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
	/// PowerTransferMenuOption, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IPowerTransferMenuOption :
		IDataContainer
	{
		/// <remarks>
		/// PowerTransferMenuOptionUIAsset: 'PowerTransferMenuOptionUIAsset' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IPowerTransferMenuOptionUIAsset? PowerTransferMenuOptionUIAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerTransferMenuEmpireAction: 'EmergencyPowerTransfer' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		EmergencyPowerTransfer PowerTransferMenuEmpireAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PowerTransferMenuRebelAction: 'StarshipShieldPriority' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		StarshipShieldPriority PowerTransferMenuRebelAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
