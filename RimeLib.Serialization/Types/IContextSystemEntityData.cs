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
	/// ContextSystemEntityData, declared in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IContextSystemEntityData :
		IEntityData,
		IAudioEventDescHandlerData
	{
		/// <remarks>
		/// ContextSystem: 'ContextSystem' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IContextSystem? ContextSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePassives: 'Boolean' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		bool EnablePassives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlwaysSendFollowEvents: 'Boolean' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		bool AlwaysSendFollowEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateOnCreation: 'Boolean' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: true in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		bool ActivateOnCreation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UsesSyncUpdating: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: false in Genesis.<br/>
		/// </remarks>
		bool UsesSyncUpdating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
