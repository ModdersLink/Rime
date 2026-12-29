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
	/// ATBeyondCharacterVelocityDirectionCollisionConditionNode, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IATBeyondCharacterVelocityDirectionCollisionConditionNode :
		IATConditionNode
	{
		/// <remarks>
		/// InputVelocity: 'ATVectorInput' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IATVectorInput? InputVelocity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionNormal: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef CollisionNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollisionPosition: 'AntRef' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond.<br/>
		/// </remarks>
		IAntRef CollisionPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckDistance: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 5.0 in Beyond.<br/>
		/// </remarks>
		float CheckDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableIndex: 'Int32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		int AnimatableIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalDegreesToIgnore: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 45.0 in Beyond.<br/>
		/// </remarks>
		float VerticalDegreesToIgnore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSlopeToIgnore: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 75.0 in Beyond.<br/>
		/// </remarks>
		float MaxSlopeToIgnore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
