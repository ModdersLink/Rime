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
	/// BeyondDrivenRagdollComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondDrivenRagdollComponentData :
		IDrivenRagdollComponentData
	{
		/// <remarks>
		/// ReferenceSocket: 'SocketId' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ISocketId ReferenceSocket
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BeyondDrivenRagdollBinding: 'BeyondDrivenRagdollComponentBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { IsRagdollLoose: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, EntityToRagdollEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollFallingDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IBeyondDrivenRagdollComponentBinding BeyondDrivenRagdollBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceDisabledPreset: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool ForceDisabledPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RecoverTowardHead: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool RecoverTowardHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
