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
	/// StateMachineSchematicsCreatorBaseEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStateMachineSchematicsCreatorBaseEntityData :
		IStateMachineExpressionCreatorBaseEntityData,
		IEntityData
	{
		/// <remarks>
		/// StateMachineDeclaration: 'StateMachineDeclaration' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IStateMachineDeclaration? StateMachineDeclaration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateId: 'Int32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		int StateId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldHashes: 'DataEntityFieldHashInfo[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		new IList<IDataEntityFieldHashInfo> FieldHashes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Asset: 'SchematicsBaseAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		new ISchematicsBaseAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WriteOnEvent: 'ScriptableStateWriteOnEvent[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		new IList<IScriptableStateWriteOnEvent> WriteOnEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateMode: 'UpdateMode' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		new UpdateMode UpdateMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRoundRobinUpdater: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// </remarks>
		new bool UseRoundRobinUpdater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
