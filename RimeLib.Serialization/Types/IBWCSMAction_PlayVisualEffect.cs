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
	/// BWCSMAction_PlayVisualEffect, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Beyond, Contact, Morrison.<br/>
	/// Default of BWCSMAction.SuppressClientServerDeSyncWarning: true in Beyond.<br/>
	/// </remarks>
	public interface IBWCSMAction_PlayVisualEffect :
		IBWCSMAction,
		IBWCSMPresentationAction
	{
		/// <remarks>
		/// VisualEffectData: 'EffectBlueprint' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IEffectBlueprint? VisualEffectData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpace: 'TransformSpaceProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		ITransformSpaceProvider? TransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationC: 'TransformProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ITransformProvider? LocationC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'BWEffectParameterAssignment[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<IBWEffectParameterAssignment?> EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationA: 'TransformProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ITransformProvider? LocationA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleProvider: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? ScaleProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Location: 'TransformProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ITransformProvider? Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationB: 'TransformProvider' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		ITransformProvider? LocationB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: 1.0 in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearVFXOnTerminate: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool ClearVFXOnTerminate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportCrustEffect: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: false in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool SupportCrustEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerminateWithAction: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool TerminateWithAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttachedAfterTerminate: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool StayAttachedAfterTerminate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, DAI, Morrison.<br/>
		/// Default: true in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisibilityGroup: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int VisibilityGroup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideWithSubject: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HideWithSubject
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HideWhenSubjectHidden: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool HideWhenSubjectHidden
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
