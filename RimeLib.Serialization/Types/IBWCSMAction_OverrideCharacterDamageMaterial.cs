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
	/// BWCSMAction_OverrideCharacterDamageMaterial, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_OverrideCharacterDamageMaterial :
		IBWCSMAction
	{
		/// <remarks>
		/// DeflectedMaterial: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl DeflectedMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamagedMaterial: 'MaterialDecl' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Packed: 0 } in Morrison.<br/>
		/// </remarks>
		IMaterialDecl DamagedMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetAtEnd: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool ResetAtEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDeflectedMaterial: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool OverrideDeflectedMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideDamageMaterial: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool OverrideDamageMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
