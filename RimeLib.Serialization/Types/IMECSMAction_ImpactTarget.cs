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
	/// MECSMAction_ImpactTarget, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMECSMAction_ImpactTarget :
		IBWCSMAction
	{
		/// <remarks>
		/// ImpactTarget: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? ImpactTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactGiver: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? ImpactGiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactDirection: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? ImpactDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactNormal: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? ImpactNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactVelocity: 'FloatProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFloatProvider? ImpactVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetMaterial: 'MaterialDecl' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { Packed: 0 } in Contact.<br/>
		/// </remarks>
		IMaterialDecl TargetMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpactPackage: 'MEImpactPackage' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEImpactPackage? ImpactPackage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReportImpactWithItem: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? ReportImpactWithItem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMaterials: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool UseMaterials
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
