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
	/// ContextSystem, declared in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IContextSystem :
		IAsset
	{
		/// <remarks>
		/// ConditionRefList: 'ConditionReference[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IConditionReference?> ConditionRefList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameVarSystems: 'GameVarSystem[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGameVarSystem?> GameVarSystems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Contexts: 'ContextData[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextData?> Contexts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Groups: 'ContextDataGroup[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextDataGroup?> Groups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerEvents: 'ContextTriggerEvent[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextTriggerEvent?> TriggerEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParameterRefList: 'ContextParameterReference[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextParameterReference?> ParameterRefList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextDataFiles: 'ContextDataFile[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextDataFile?> ContextDataFiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EventSystem: 'BoxOfficeEventSystemDescription' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IBoxOfficeEventSystemDescription? EventSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GasScriptFiles: 'GasScriptFile[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGasScriptFile?> GasScriptFiles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterruptChannels: 'ContextInterruptChannel[]' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IContextInterruptChannel?> InterruptChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GasScripts: 'GasScriptData[]' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: none in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		IList<IGasScriptData?> GasScripts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxScriptParameterCount: 'UInt32' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint MaxScriptParameterCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxContextGroupCount: 'UInt32' in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, FC26, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		uint MaxContextGroupCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FeedbackMode: 'Boolean' in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Genesis, Madden25, Roboto, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC25, FC26, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		bool FeedbackMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputEvents: 'BoxOfficeEventSystemDescription[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<IBoxOfficeEventSystemDescription?> OutputEvents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
