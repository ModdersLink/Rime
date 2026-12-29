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
	/// MEBreakableArmorPartData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEBreakableArmorPartData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ArmorBlueprint: 'ObjectBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IObjectBlueprint? ArmorBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Health: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float Health
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachmentBoneId: 'SocketId' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { SelectedSocket: 0 } in Contact.<br/>
		/// </remarks>
		ISocketId AttachmentBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Reaction: 'MECSMReactionTypeRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { GuidHash: 0, ReactionChance: null } in Contact.<br/>
		/// </remarks>
		IMECSMReactionTypeRef Reaction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReactionType: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: -1 in Contact.<br/>
		/// </remarks>
		int OverrideReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamagePassthrough: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float DamagePassthrough
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PartBreakEffect: 'EffectBlueprint' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEffectBlueprint? PartBreakEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
