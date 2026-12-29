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
	/// BlackboardElementVector3Provider, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBlackboardElementVector3Provider :
		IVector3Provider
	{
		/// <remarks>
		/// BlackboardOwnerEntity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? BlackboardOwnerEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardElementQuery: 'BlackboardElementQuery' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementQuery? BlackboardElementQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackValue: 'Vec3' in Contact.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Contact.<br/>
		/// </remarks>
		IVec3 FallbackValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardCondition: 'BlackboardConditionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardConditionData? BlackboardCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldNameHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		uint FieldNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowFallback: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowFallback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
