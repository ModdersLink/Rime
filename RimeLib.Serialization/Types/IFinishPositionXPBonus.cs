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
	/// FinishPositionXPBonus, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// Default of XPBonus.Name: "Finish Position Bonus" in NFS12.<br/>
	/// Default of XPBonus.Description: "Finish in X position or better" in NFS12.<br/>
	/// Default of XPBonus.AwardDisplay: "Finished Position Bonus" in NFS12.<br/>
	/// Default of XPBonus.XPAward: 500 in NFS12.<br/>
	/// Default of XPBonus.AwardPostGameplay: true in NFS12.<br/>
	/// Default of XPBonus.AvailableInMP: true in NFS12.<br/>
	/// </remarks>
	public interface IFinishPositionXPBonus :
		IXPBonus
	{
		/// <remarks>
		/// BaseXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 500 in NFS12.<br/>
		/// </remarks>
		uint BaseXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionMultiplierXPAward: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 10 in NFS12.<br/>
		/// </remarks>
		uint PositionMultiplierXPAward
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionBasedAwardDisplay: 'CString' in NFS12.<br/>
		/// Flags: LayoutImmutable in NFS12.<br/>
		/// Default: "Finished %d" in NFS12.<br/>
		/// </remarks>
		string PositionBasedAwardDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BetterOrEqualToPosition: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 3 in NFS12.<br/>
		/// </remarks>
		uint BetterOrEqualToPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowNos: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: true in NFS12.<br/>
		/// </remarks>
		bool AllowNos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionBased: 'Boolean' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: false in NFS12.<br/>
		/// </remarks>
		bool PositionBased
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
