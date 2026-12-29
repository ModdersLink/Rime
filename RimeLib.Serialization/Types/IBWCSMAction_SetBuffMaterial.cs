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
	/// BWCSMAction_SetBuffMaterial, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetBuffMaterial :
		IBWCSMAction
	{
		/// <remarks>
		/// CollisionId: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string CollisionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttackingMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl AttackingMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl HealthMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BarrierMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl BarrierMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ArmoredMaterialPair: 'MaterialDecl' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { Packed: 0 } in DAI.<br/>
		/// </remarks>
		IMaterialDecl ArmoredMaterialPair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetIndex: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int TargetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetAtEnd: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool ResetAtEnd
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompleteOverride: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: false in DAI.<br/>
		/// </remarks>
		bool CompleteOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
