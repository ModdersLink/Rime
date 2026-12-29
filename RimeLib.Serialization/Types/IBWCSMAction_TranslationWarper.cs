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
	/// BWCSMAction_TranslationWarper, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_TranslationWarper :
		IBWCSMAction
	{
		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Translation: 'Vector3Provider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IVector3Provider? Translation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlignmentDataPointer: 'AntRef' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef AlignmentDataPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Space: 'BWCSMAction_TranslationWarperSpace' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		BWCSMAction_TranslationWarperSpace Space
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendType: 'BWCSMStateBlendType' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		BWCSMStateBlendType BlendType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animatable: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		int Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverwriteOtherMovement: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool OverwriteOtherMovement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
