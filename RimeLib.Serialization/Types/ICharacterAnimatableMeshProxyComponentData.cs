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
	/// CharacterAnimatableMeshProxyComponentData, declared in Casablanca, Incom, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Tunguska, Walrus, Whiteshark.<br/>
	/// Default of MeshComponentData.ExtractMeshTransforms: true in Whiteshark.<br/>
	/// </remarks>
	public interface ICharacterAnimatableMeshProxyComponentData :
		IFakePhysicsMeshComponentData,
		IMeshComponentData
	{
		/// <remarks>
		/// MeshTransforms: 'LinearTransform[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		new IList<ILinearTransform> MeshTransforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'CharacterAnimatableMeshProxyComponentBinding' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, none in Tunguska.<br/>
		/// Default: { Enable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WriteTransformToAimRotationBone: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { Enable: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		ICharacterAnimatableMeshProxyComponentBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
