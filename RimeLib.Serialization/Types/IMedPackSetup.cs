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
	/// MedPackSetup, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond.<br/>
	/// </remarks>
	public interface IMedPackSetup
	{
		/// <remarks>
		/// LargeMedPack: 'MedPackEntry' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 } in Beyond.<br/>
		/// </remarks>
		IMedPackEntry LargeMedPack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SmallMedPack: 'MedPackEntry' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 } in Beyond.<br/>
		/// </remarks>
		IMedPackEntry SmallMedPack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MediumMedPack: 'MedPackEntry' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { MedPackDataID: { Id: 0 }, MinHealthThreshold: 0.0, MaxHealthThreshold: 1.0 } in Beyond.<br/>
		/// </remarks>
		IMedPackEntry MediumMedPack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
